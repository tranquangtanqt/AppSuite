using DbTools.Core;

namespace DbTools.Tests;

/// <summary>Kế hoạch (EXPLAIN dạng cây) ở trang Chạy SQL - phần không cần DB: chọn câu, đọc JSON, tô màu, dạng chữ.</summary>
public class ExplainPlanTests
{
    /// <summary>EXPLAIN (FORMAT JSON, ANALYZE, BUFFERS) kiểu PostgreSQL 17: Hash Join → Seq Scan orders (lọc bỏ nhiều) + Hash → Seq Scan customer.</summary>
    private const string Analyzed = """
        [
          {
            "Plan": {
              "Node Type": "Sort", "Parallel Aware": false, "Async Capable": false,
              "Startup Cost": 120.5, "Total Cost": 121.0, "Plan Rows": 20, "Plan Width": 40,
              "Actual Startup Time": 9.5, "Actual Total Time": 10.0, "Actual Rows": 2500, "Actual Loops": 1,
              "Sort Key": ["o.order_date DESC"], "Sort Method": "external merge", "Sort Space Used": 4096, "Sort Space Type": "Disk",
              "Shared Hit Blocks": 30,
              "Plans": [
                {
                  "Node Type": "Hash Join", "Parent Relationship": "Outer", "Parallel Aware": false, "Join Type": "Left",
                  "Startup Cost": 10.0, "Total Cost": 110.0, "Plan Rows": 20, "Plan Width": 40,
                  "Actual Startup Time": 0.5, "Actual Total Time": 8.0, "Actual Rows": 2500, "Actual Loops": 1,
                  "Hash Cond": "(o.customer_id = c.customer_id)",
                  "Plans": [
                    {
                      "Node Type": "Seq Scan", "Parent Relationship": "Outer", "Parallel Aware": false,
                      "Relation Name": "orders", "Alias": "o",
                      "Startup Cost": 0.0, "Total Cost": 90.0, "Plan Rows": 20, "Plan Width": 30,
                      "Actual Startup Time": 0.01, "Actual Total Time": 6.0, "Actual Rows": 2500, "Actual Loops": 1,
                      "Filter": "(total > 100000)", "Rows Removed by Filter": 500,
                      "Shared Hit Blocks": 25
                    },
                    {
                      "Node Type": "Hash", "Parent Relationship": "Inner", "Parallel Aware": false,
                      "Startup Cost": 5.0, "Total Cost": 5.0, "Plan Rows": 500, "Plan Width": 10,
                      "Actual Startup Time": 0.4, "Actual Total Time": 0.4, "Actual Rows": 500, "Actual Loops": 1,
                      "Hash Buckets": 1024, "Hash Batches": 1, "Original Hash Batches": 1, "Peak Memory Usage": 30,
                      "Plans": [
                        {
                          "Node Type": "Seq Scan", "Parent Relationship": "Outer", "Parallel Aware": false,
                          "Relation Name": "customer", "Alias": "c",
                          "Startup Cost": 0.0, "Total Cost": 5.0, "Plan Rows": 500, "Plan Width": 10,
                          "Actual Startup Time": 0.01, "Actual Total Time": 0.3, "Actual Rows": 500, "Actual Loops": 1
                        }
                      ]
                    }
                  ]
                }
              ]
            },
            "Planning": { "Shared Hit Blocks": 4 },
            "Planning Time": 0.2,
            "Triggers": [],
            "Execution Time": 10.5
          }
        ]
        """;

    [Fact]
    public void Parse_builds_tree_with_titles_and_self_time()
    {
        var plan = ExplainPlan.Parse(Analyzed);
        Assert.True(plan.Analyze);
        Assert.Equal(0.2, plan.PlanningMs);
        Assert.Equal(10.5, plan.ExecutionMs);
        var all = plan.All().ToList();
        Assert.Equal(["Sort", "Hash Join (Left)", "Seq Scan on orders o", "Hash", "Seq Scan on customer c"], all.Select(n => n.Title));
        Assert.Equal([0, 1, 2, 2, 3], all.Select(n => n.Depth));
        Assert.Equal(2.0, all[0].SelfMs!.Value, 3);   // 10 - 8
        Assert.Equal(1.6, all[1].SelfMs!.Value, 3);   // 8 - 6 - 0.4
        Assert.Equal(6.0, all[2].SelfMs!.Value, 3);
        Assert.Equal(6.0 * 100 / 10.5, all[2].Percent!.Value, 3);
        Assert.Equal(all[2], plan.Slowest);
        Assert.Equal("(o.customer_id = c.customer_id)", all[1].Detail("Hash Cond"));
        Assert.Equal("o.order_date DESC", all[0].Detail("Sort Key"));
        Assert.Null(all[2].Detail("Alias")); // đã có trong tiêu đề
    }

    [Fact]
    public void Flags_hot_time_big_seq_scan_misestimate_and_disk()
    {
        var plan = ExplainPlan.Parse(Analyzed, new Dictionary<string, double> { ["customer"] = 50_000 });
        var all = plan.All().ToList();
        // Sort: ghi ra đĩa + ước lượng 20 / thật 2.500 → cam
        Assert.Equal(PlanFlag.Warn, all[0].Flag);
        Assert.Contains(all[0].Reasons, r => r.Contains("sort ghi ra đĩa", StringComparison.Ordinal));
        Assert.Contains(all[0].Reasons, r => r.Contains("lệch 125×", StringComparison.Ordinal));
        // Seq Scan orders: 57% thời gian → đỏ (bảng nhỏ 3.000 dòng nên không vì bảng lớn)
        Assert.Equal(PlanFlag.Hot, all[2].Flag);
        Assert.Contains(all[2].Reasons, r => r.StartsWith("chiếm 57%", StringComparison.Ordinal));
        Assert.DoesNotContain(all[2].Reasons, r => r.Contains("đọc tuần tự", StringComparison.Ordinal));
        // Seq Scan customer: bảng ~50.000 dòng (reltuples) → đỏ dù nhanh
        Assert.Equal(PlanFlag.Hot, all[4].Flag);
        Assert.Contains($"~{50_000:N0} dòng", all[4].Reasons.Single(), StringComparison.Ordinal);
        Assert.Equal(PlanFlag.None, all[3].Flag);
        Assert.Equal(["orders", "customer"], ExplainPlan.SeqScanRelations(plan));
        Assert.Contains("2 nút đỏ", ExplainPlan.Summary(plan), StringComparison.Ordinal);
        Assert.StartsWith($"chạy {10.5:N1} ms (lập kế hoạch {0.2:N1} ms) · tốn nhất: Seq Scan on orders o", ExplainPlan.Summary(plan), StringComparison.Ordinal);
    }

    [Fact]
    public void Plain_explain_has_no_times_and_flags_only_big_seq_scan()
    {
        const string json = """
            [{"Plan": {"Node Type": "Aggregate", "Strategy": "Hashed", "Partial Mode": "Simple", "Startup Cost": 1, "Total Cost": 2,
              "Plan Rows": 10, "Plan Width": 8, "Group Key": ["status"],
              "Plans": [{"Node Type": "Index Only Scan", "Parent Relationship": "Outer", "Scan Direction": "Backward",
                "Index Name": "ix_a", "Relation Name": "big", "Alias": "b", "Startup Cost": 0, "Total Cost": 1, "Plan Rows": 90000, "Plan Width": 8},
                {"Node Type": "Seq Scan", "Parent Relationship": "SubPlan", "Subplan Name": "SubPlan 1", "Relation Name": "big", "Alias": "big",
                 "Startup Cost": 0, "Total Cost": 1, "Plan Rows": 12000, "Plan Width": 8}]}}]
            """;
        var plan = ExplainPlan.Parse(json);
        Assert.False(plan.Analyze);
        var all = plan.All().ToList();
        Assert.Equal(["HashAggregate", "Index Only Scan Backward using ix_a on big b", "SubPlan 1: Seq Scan on big"], all.Select(n => n.Title));
        Assert.All(all, n => Assert.Null(n.SelfMs));
        Assert.Equal([PlanFlag.None, PlanFlag.None, PlanFlag.Hot], all.Select(n => n.Flag)); // 12.000 dòng ra ≥ 10.000
        Assert.Contains("ước lượng: chi phí 2", ExplainPlan.Summary(plan), StringComparison.Ordinal);
    }

    [Fact]
    public void Text_looks_like_psql()
    {
        var text = ExplainPlan.ToText(ExplainPlan.Parse(Analyzed)).ReplaceLineEndings("\n");
        Assert.StartsWith("Sort  (cost=120.50..121.00 rows=20 width=40) (actual time=9.500..10.000 rows=2500 loops=1)\n  Sort Key: o.order_date DESC\n", text);
        Assert.Contains("\n  ->  Hash Join (Left)  (cost=10.00..110.00", text);
        Assert.Contains("\n        Hash Cond: (o.customer_id = c.customer_id)\n", text);
        Assert.Contains("\n        ->  Seq Scan on orders o  (cost=", text);
        Assert.Contains("\n              Rows Removed by Filter: 500\n", text);
        Assert.EndsWith("Planning Time: 0.200 ms\nExecution Time: 10.500 ms", text);
    }

    [Fact]
    public void Pick_uses_statement_at_caret_or_single_selected_statement()
    {
        var all = "SELECT 1;\rSELECT * FROM t\rWHERE a = 1;\r\r";
        Assert.Equal(("SELECT 1", 1, null), ExplainPlan.Pick(all, "", 0, 3));
        Assert.Equal(("SELECT * FROM t\nWHERE a = 1", 2, null), ExplainPlan.Pick(all, "", 0, 15));
        Assert.Equal(("SELECT * FROM t\nWHERE a = 1", 2, null), ExplainPlan.Pick(all, "", 0, all.Length)); // sau câu cuối
        Assert.Equal(("SELECT 1", 1, null), ExplainPlan.Pick(all, "SELECT 1", 0, 8));
        Assert.Contains("2 câu", ExplainPlan.Pick(all, all, 0, 0).Error, StringComparison.Ordinal);
        Assert.Contains("đã là EXPLAIN", ExplainPlan.Pick("explain select 1", "", 0, 0).Error, StringComparison.Ordinal);
        Assert.Contains("COMMIT", ExplainPlan.Pick("commit", "", 0, 0).Error, StringComparison.Ordinal);
        Assert.NotNull(ExplainPlan.Pick("  ", "", 0, 0).Error);
        Assert.Equal("EXPLAIN (FORMAT JSON, ANALYZE, BUFFERS) select 1", ExplainPlan.ExplainSql("select 1 ; ", true));
        Assert.Equal("EXPLAIN (FORMAT JSON) select 1", ExplainPlan.ExplainSql("select 1", false));
    }
}

using System.Globalization;
using System.Text;
using System.Text.Json;

namespace DbTools.Core;

/// <summary>Mức đánh dấu 1 nút: Hot (đỏ) = chiếm nhiều thời gian / Seq Scan bảng lớn; Warn (cam) = ước lượng lệch nhiều / ghi ra đĩa.</summary>
public enum PlanFlag
{
    None,
    Warn,
    Hot,
}

/// <summary>1 nút của kế hoạch. Thời gian / số dòng thật là tổng mọi lần lặp (Actual × Loops) - như cách đọc thường dùng.</summary>
public sealed class PlanNode
{
    public required int Id { get; init; }
    public required int Depth { get; init; }
    public required string NodeType { get; init; }
    public required string Title { get; init; }
    public string Relation { get; init; } = string.Empty;
    public double TotalCost { get; init; }
    public double StartupCost { get; init; }
    public double PlanRows { get; init; }
    public int PlanWidth { get; init; }
    public double? ActualRows { get; init; }
    public double? Loops { get; init; }
    public double? ActualStartupMs { get; init; }
    public double? ActualTotalMs { get; init; }

    /// <summary>Thời gian của riêng nút (trừ các nút con), ms.</summary>
    public double? SelfMs { get; set; }

    /// <summary>Phần trăm thời gian cả câu (0-100).</summary>
    public double? Percent { get; set; }

    public PlanFlag Flag { get; set; }

    /// <summary>Lý do tô màu (hiện ở ô chi tiết).</summary>
    public List<string> Reasons { get; } = [];

    /// <summary>Các thuộc tính khác của nút (Filter, Index Cond, Sort Key, Buffers...) theo thứ tự PostgreSQL trả về.</summary>
    public List<(string Key, string Value)> Details { get; } = [];

    public List<PlanNode> Children { get; } = [];

    /// <summary>Tổng số dòng thật (mỗi lần lặp × số lần lặp).</summary>
    public double? TotalActualRows => ActualRows * (Loops ?? 1);

    /// <summary>Tổng thời gian gồm cả nút con.</summary>
    public double? InclusiveMs => ActualTotalMs * (Loops ?? 1);

    public string? Detail(string key) => Details.FirstOrDefault(d => d.Key == key).Value;
}

public sealed class PlanResult
{
    public required PlanNode Root { get; init; }
    public required bool Analyze { get; init; }
    public double? PlanningMs { get; init; }
    public double? ExecutionMs { get; init; }

    /// <summary>Thời gian trigger (ANALYZE câu ghi - ít gặp vì luôn chạy chỉ đọc).</summary>
    public List<string> Triggers { get; } = [];

    public IEnumerable<PlanNode> All() => Walk(Root);

    private static IEnumerable<PlanNode> Walk(PlanNode n) => new[] { n }.Concat(n.Children.SelectMany(Walk));

    /// <summary>Nút tốn thời gian riêng nhiều nhất (chỉ khi ANALYZE).</summary>
    public PlanNode? Slowest => Analyze ? All().Where(n => n.SelfMs is not null).MaxBy(n => n.SelfMs) : null;
}

/// <summary>
/// Trang Chạy SQL → Kế hoạch: EXPLAIN (FORMAT JSON [, ANALYZE, BUFFERS]) của 1 câu, đọc thành cây + tô màu: đỏ = nút chiếm
/// ≥ 30% thời gian (ANALYZE) hoặc Seq Scan bảng ≥ 10.000 dòng; cam = số dòng ước lượng lệch thật ≥ 10 lần (có ≥ 100 dòng) hoặc
/// sort / hash ghi ra đĩa. Chạy luôn trong giao dịch READ ONLY rồi ROLLBACK (Services\PgQuery.ExplainAsync).
/// </summary>
public static class ExplainPlan
{
    public const double HotPercent = 30;
    public const double BigTableRows = 10_000;
    public const double MisestimateRatio = 10;
    public const double MisestimateMinRows = 100;

    /// <summary>
    /// Câu cần EXPLAIN: có bôi đen thì đoạn đó (phải đúng 1 câu), không thì câu chứa con trỏ (con trỏ sau câu cuối = câu cuối).
    /// Trả (câu, dòng bắt đầu) hoặc lỗi.
    /// </summary>
    public static (string? Sql, int Line, string? Error) Pick(string all, string? selected, int selectionStart, int caret)
    {
        if (!string.IsNullOrWhiteSpace(selected))
        {
            var (text, offset) = QuickQuery.Pick(all, selected, selectionStart);
            var statements = SqlSplitter.Split(text.ReplaceLineEndings("\n")).Statements;
            return statements.Count == 1
                ? Check(statements[0].Text, statements[0].StartLine + offset)
                : (null, 0, statements.Count == 0 ? "Đoạn bôi đen không có câu nào." : $"Đoạn bôi đen có {statements.Count} câu - EXPLAIN từng câu một.");
        }
        var split = SqlSplitter.Split(all.ReplaceLineEndings("\n")).Statements;
        if (split.Count == 0)
        {
            return (null, 0, "Chưa có câu nào để xem kế hoạch.");
        }
        var current = split.LastOrDefault(s => s.Offset <= caret) ?? split[0];
        return Check(current.Text, current.StartLine);
    }

    private static (string? Sql, int Line, string? Error) Check(string sql, int line)
    {
        var tokens = SqlLexer.Tokenize(sql);
        if (tokens.Count > 0 && tokens[0].IsWord("explain"))
        {
            return (null, line, $"Dòng {line}: câu đã là EXPLAIN - bỏ chữ EXPLAIN (...) rồi bấm Kế hoạch.");
        }
        if (QuickQuery.TransactionControl(sql) is { } what)
        {
            return (null, line, $"Dòng {line}: {what} không có kế hoạch.");
        }
        return (sql.Trim(), line, null);
    }

    public static string ExplainSql(string sql, bool analyze) =>
        $"EXPLAIN (FORMAT JSON{(analyze ? ", ANALYZE, BUFFERS" : string.Empty)}) {sql.TrimEnd().TrimEnd(';').TrimEnd()}";

    /// <summary>Tên bảng của các nút Seq Scan (để hỏi số dòng ước lượng của bảng - JSON chỉ có số dòng đi ra sau lọc).</summary>
    public static IEnumerable<string> SeqScanRelations(PlanResult plan) =>
        plan.All().Where(n => n.NodeType == "Seq Scan" && n.Relation.Length > 0).Select(n => n.Relation).Distinct(StringComparer.Ordinal);

    /// <summary>Đọc kết quả EXPLAIN (FORMAT JSON). <paramref name="tableRows"/>: số dòng ước lượng của bảng theo tên (có thể thiếu).</summary>
    public static PlanResult Parse(string json, IReadOnlyDictionary<string, double>? tableRows = null)
    {
        using var doc = JsonDocument.Parse(json);
        var top = doc.RootElement.ValueKind == JsonValueKind.Array ? doc.RootElement[0] : doc.RootElement;
        var id = 0;
        var root = ReadNode(top.GetProperty("Plan"), 0, ref id);
        var analyze = root.ActualTotalMs is not null;
        var result = new PlanResult
        {
            Root = root,
            Analyze = analyze,
            PlanningMs = top.TryGetProperty("Planning Time", out var p) ? p.GetDouble() : null,
            ExecutionMs = top.TryGetProperty("Execution Time", out var e) ? e.GetDouble() : null,
        };
        if (top.TryGetProperty("Triggers", out var triggers))
        {
            foreach (var t in triggers.EnumerateArray())
            {
                result.Triggers.Add($"{Str(t, "Trigger Name")}{(t.TryGetProperty("Relation", out var r) ? " trên " + r.GetString() : string.Empty)}: "
                    + $"{Num(t, "Time"):0.###} ms, {Num(t, "Calls"):0} lần");
            }
        }
        Mark(result, tableRows ?? new Dictionary<string, double>());
        return result;
    }

    private static readonly HashSet<string> Shown = new(StringComparer.Ordinal)
    {
        "Node Type", "Plans", "Startup Cost", "Total Cost", "Plan Rows", "Plan Width", "Actual Startup Time", "Actual Total Time",
        "Actual Rows", "Actual Loops", "Relation Name", "Alias", "Index Name", "Join Type", "Strategy", "Partial Mode",
        "Parent Relationship", "Subplan Name", "CTE Name", "Function Name", "Scan Direction", "Parallel Aware", "Async Capable",
        "Operation", "Schema",
    };

    private static PlanNode ReadNode(JsonElement e, int depth, ref int id)
    {
        var type = Str(e, "Node Type");
        var node = new PlanNode
        {
            Id = id++,
            Depth = depth,
            NodeType = type,
            Title = Title(e, type),
            Relation = Str(e, "Relation Name"),
            StartupCost = Num(e, "Startup Cost") ?? 0,
            TotalCost = Num(e, "Total Cost") ?? 0,
            PlanRows = Num(e, "Plan Rows") ?? 0,
            PlanWidth = (int)(Num(e, "Plan Width") ?? 0),
            ActualRows = Num(e, "Actual Rows"),
            Loops = Num(e, "Actual Loops"),
            ActualStartupMs = Num(e, "Actual Startup Time"),
            ActualTotalMs = Num(e, "Actual Total Time"),
        };
        foreach (var prop in e.EnumerateObject().Where(x => !Shown.Contains(x.Name)))
        {
            node.Details.Add((prop.Name, Text(prop.Value)));
        }
        if (e.TryGetProperty("Plans", out var plans))
        {
            foreach (var child in plans.EnumerateArray())
            {
                node.Children.Add(ReadNode(child, depth + 1, ref id));
            }
        }
        return node;
    }

    /// <summary>Tiêu đề kiểu psql: "Hash Join (Left)", "Index Scan using ix on orders o", "Aggregate (Hashed)", "CTE Scan on x".</summary>
    private static string Title(JsonElement e, string type)
    {
        var sb = new StringBuilder();
        if (Str(e, "Parallel Aware") == "true")
        {
            sb.Append("Parallel ");
        }
        sb.Append(type switch
        {
            "Aggregate" when Str(e, "Strategy") is { Length: > 0 } s and not "Plain" => $"{s switch { "Hashed" => "Hash", "Sorted" => "Group", _ => s }}Aggregate",
            "ModifyTable" when Str(e, "Operation") is { Length: > 0 } op => op,
            _ => type,
        });
        if (Str(e, "Join Type") is { Length: > 0 } join && join != "Inner")
        {
            sb.Append($" ({join})");
        }
        if (Str(e, "Scan Direction") == "Backward")
        {
            sb.Append(" Backward");
        }
        if (Str(e, "Index Name") is { Length: > 0 } index)
        {
            sb.Append(" using ").Append(index);
        }
        var target = Str(e, "Relation Name") is { Length: > 0 } rel ? rel
            : Str(e, "CTE Name") is { Length: > 0 } cte ? cte
            : Str(e, "Function Name") is { Length: > 0 } fn ? fn + "()"
            : string.Empty;
        if (target.Length > 0)
        {
            sb.Append(" on ").Append(target);
            if (Str(e, "Alias") is { Length: > 0 } alias && alias != Str(e, "Relation Name") && alias != Str(e, "CTE Name"))
            {
                sb.Append(' ').Append(alias);
            }
        }
        if (Str(e, "Subplan Name") is { Length: > 0 } sub)
        {
            sb.Insert(0, sub + ": ");
        }
        return sb.ToString();
    }

    private static void Mark(PlanResult plan, IReadOnlyDictionary<string, double> tableRows)
    {
        var total = plan.ExecutionMs ?? plan.Root.InclusiveMs;
        foreach (var n in plan.All())
        {
            if (plan.Analyze && n.InclusiveMs is { } inclusive)
            {
                // Nút con chạy song song (Parallel) có thời gian mỗi lần lặp là trung bình mỗi worker → có thể vượt nút cha: chặn ở 0
                var self = inclusive - n.Children.Sum(c => c.InclusiveMs ?? 0);
                n.SelfMs = Math.Max(0, self);
                n.Percent = total is > 0 ? Math.Min(100, n.SelfMs.Value * 100 / total.Value) : null;
                if (n.Percent >= HotPercent)
                {
                    Flag(n, PlanFlag.Hot, $"chiếm {n.Percent:0}% thời gian câu");
                }
            }
            if (n.NodeType == "Seq Scan")
            {
                var scanned = Math.Max(n.PlanRows, tableRows.GetValueOrDefault(n.Relation));
                if (n.TotalActualRows is { } actual)
                {
                    scanned = Math.Max(scanned, actual + Num(n, "Rows Removed by Filter") * (n.Loops ?? 1));
                }
                if (scanned >= BigTableRows)
                {
                    Flag(n, PlanFlag.Hot, $"đọc tuần tự cả bảng ~{scanned:N0} dòng (index không dùng được / không có)");
                }
            }
            if (n.TotalActualRows is { } real)
            {
                var estimated = n.PlanRows * (n.Loops ?? 1);
                var ratio = Math.Max(real, 1) / Math.Max(estimated, 1);
                if (Math.Max(real, estimated) >= MisestimateMinRows && (ratio >= MisestimateRatio || ratio <= 1 / MisestimateRatio))
                {
                    Flag(n, PlanFlag.Warn, $"ước lượng {estimated:N0} dòng, thật {real:N0} (lệch {Math.Max(ratio, 1 / ratio):0}×) - thống kê cũ? thử ANALYZE bảng");
                }
            }
            if (n.Detail("Sort Space Type") == "Disk" || n.Detail("Sort Method")?.Contains("external", StringComparison.OrdinalIgnoreCase) == true)
            {
                Flag(n, PlanFlag.Warn, $"sort ghi ra đĩa ({n.Detail("Sort Space Used")} kB) - work_mem nhỏ so với dữ liệu");
            }
            if (Num(n, "Hash Batches") > 1 || Num(n, "Original Hash Batches") > 1)
            {
                Flag(n, PlanFlag.Warn, $"hash chia {n.Detail("Hash Batches")} đợt (ghi ra đĩa) - work_mem nhỏ so với dữ liệu");
            }
        }
    }

    private static void Flag(PlanNode n, PlanFlag flag, string reason)
    {
        n.Reasons.Add(reason);
        if (flag > n.Flag)
        {
            n.Flag = flag;
        }
    }

    private static double Num(PlanNode n, string key) =>
        double.TryParse(n.Detail(key), NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : 0;

    private static string Str(JsonElement e, string key) => e.TryGetProperty(key, out var v) ? Text(v) : string.Empty;

    private static double? Num(JsonElement e, string key) => e.TryGetProperty(key, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDouble() : null;

    private static string Text(JsonElement v) => v.ValueKind switch
    {
        JsonValueKind.String => v.GetString() ?? string.Empty,
        JsonValueKind.True => "true",
        JsonValueKind.False => "false",
        JsonValueKind.Number => v.GetRawText(),
        JsonValueKind.Array => string.Join(", ", v.EnumerateArray().Select(Text)),
        JsonValueKind.Null => "NULL",
        _ => v.GetRawText(),
    };

    /// <summary>1 dòng số liệu của nút như psql: (cost=..) (actual time=.. rows=.. loops=..).</summary>
    public static string Numbers(PlanNode n)
    {
        var s = string.Create(CultureInfo.InvariantCulture, $"(cost={n.StartupCost:0.00}..{n.TotalCost:0.00} rows={n.PlanRows:0} width={n.PlanWidth})");
        if (n.ActualTotalMs is not null)
        {
            s += string.Create(CultureInfo.InvariantCulture, $" (actual time={n.ActualStartupMs:0.000}..{n.ActualTotalMs:0.000} rows={n.ActualRows:0} loops={n.Loops:0})");
        }
        return s;
    }

    /// <summary>Kế hoạch dạng chữ (giống EXPLAIN của psql) để chép gửi người khác.</summary>
    public static string ToText(PlanResult plan)
    {
        var sb = new StringBuilder();
        foreach (var n in plan.All())
        {
            var pad = n.Depth == 0 ? string.Empty : new string(' ', n.Depth * 6 - 4) + "->  ";
            sb.Append(pad).Append(n.Title).Append("  ").AppendLine(Numbers(n));
            var detailPad = new string(' ', n.Depth == 0 ? 2 : n.Depth * 6 + 2);
            foreach (var (key, value) in n.Details)
            {
                sb.Append(detailPad).Append(key).Append(": ").AppendLine(value);
            }
        }
        if (plan.PlanningMs is { } planning)
        {
            sb.AppendLine(string.Create(CultureInfo.InvariantCulture, $"Planning Time: {planning:0.000} ms"));
        }
        foreach (var t in plan.Triggers)
        {
            sb.Append("Trigger ").AppendLine(t);
        }
        if (plan.ExecutionMs is { } execution)
        {
            sb.AppendLine(string.Create(CultureInfo.InvariantCulture, $"Execution Time: {execution:0.000} ms"));
        }
        return sb.ToString().TrimEnd();
    }

    /// <summary>Dòng tóm tắt trên cây.</summary>
    public static string Summary(PlanResult plan)
    {
        var hot = plan.All().Count(n => n.Flag == PlanFlag.Hot);
        var warn = plan.All().Count(n => n.Flag == PlanFlag.Warn);
        var parts = new List<string>();
        if (plan.Analyze)
        {
            parts.Add($"chạy {plan.ExecutionMs:N1} ms (lập kế hoạch {plan.PlanningMs:N1} ms)");
            if (plan.Slowest is { } slow)
            {
                parts.Add($"tốn nhất: {slow.Title} {slow.SelfMs:N1} ms ({slow.Percent:0}%)");
            }
        }
        else
        {
            parts.Add($"ước lượng: chi phí {plan.Root.TotalCost:N0}, {plan.Root.PlanRows:N0} dòng (chưa chạy thật - tích ANALYZE để đo thời gian)");
        }
        parts.Add(plan.All().Count() + " nút");
        if (hot > 0)
        {
            parts.Add($"{hot} nút đỏ");
        }
        if (warn > 0)
        {
            parts.Add($"{warn} nút cam");
        }
        return string.Join(" · ", parts);
    }
}

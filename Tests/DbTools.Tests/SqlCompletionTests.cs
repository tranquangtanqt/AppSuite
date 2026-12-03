using DbTools.Core;

namespace DbTools.Tests;

/// <summary>Gợi ý tên ở Chạy SQL (<see cref="SqlCompletion"/>) và Dựng SELECT theo khoá ngoại (<see cref="JoinPlanner"/>).</summary>
public class SqlCompletionTests
{
    /// <summary>DB mẫu kiểu "shop": public.customer / orders / order_item, master.product (khác schema), view, bảng tự tham chiếu.</summary>
    internal static SqlCatalog Shop(params string[] searchPath)
    {
        static CatColumn Col(string name, string type, bool notNull = false, bool pk = false, string comment = "") => new(name, type, notNull, pk, comment);
        var customer = new CatTable(1, "public", "customer", "r", "Khách hàng",
            [Col("customer_id", "integer", true, true, "Mã khách"), Col("customer_name", "character varying(100)", true, false, "Tên khách"), Col("email", "text")]);
        var orders = new CatTable(2, "public", "orders", "r", "Đơn hàng",
            [Col("order_id", "integer", true, true, "Mã đơn"), Col("customer_id", "integer", true), Col("coupon_code", "text"), Col("total", "numeric(14,2)")]);
        var item = new CatTable(3, "public", "order_item", "r", "Chi tiết đơn hàng",
            [Col("order_id", "integer", true, true), Col("line_no", "integer", true, true), Col("product_id", "integer", true), Col("quantity", "integer")]);
        var product = new CatTable(4, "master", "product", "r", "Sản phẩm",
            [Col("product_id", "integer", true, true), Col("product_name", "text", true, false, "Tên hàng")]);
        var view = new CatTable(5, "public", "v_order_summary", "v", "", [Col("order_id", "integer"), Col("total", "numeric")]);
        var coupon = new CatTable(6, "public", "coupon", "r", "", [Col("coupon_code", "text", true, true)]);
        var employee = new CatTable(7, "public", "employee", "r", "", [Col("emp_id", "integer", true, true), Col("manager_id", "integer")]);
        var other = new CatTable(8, "khac", "customer", "r", "Khách (bản khác)", [Col("id", "integer", true, true)]);
        CatForeignKey[] keys =
        [
            new("orders_customer_id_fkey", 2, ["customer_id"], 1, ["customer_id"], false),
            new("orders_coupon_code_fkey", 2, ["coupon_code"], 6, ["coupon_code"], true),
            new("order_item_order_id_fkey", 3, ["order_id"], 2, ["order_id"], false),
            new("order_item_product_id_fkey", 3, ["product_id"], 4, ["product_id"], false),
            new("employee_manager_fkey", 7, ["manager_id"], 7, ["emp_id"], true),
            new("dangling", 3, ["order_id"], 99, ["x"], false), // bảng không có trong danh mục: bỏ
        ];
        return new SqlCatalog([customer, orders, item, product, view, coupon, employee, other], keys, searchPath.Length > 0 ? searchPath : ["public"]);
    }

    /// <summary>Gợi ý tại vị trí dấu | trong <paramref name="sql"/>.</summary>
    private static CompletionResult? At(string sql, SqlCatalog? catalog = null)
    {
        var caret = sql.IndexOf('|', StringComparison.Ordinal);
        return SqlCompletion.Suggest(sql.Remove(caret, 1), caret, catalog ?? Shop());
    }

    [Fact]
    public void Catalog_finds_by_search_path_and_writes_schema_only_when_needed()
    {
        var c = Shop();
        Assert.Equal(1u, c.Find(null, "customer")!.Oid);
        Assert.Equal(8u, c.Find("khac", "customer")!.Oid);
        Assert.Equal(2u, c.Find(null, "ORDERS")!.Oid); // không phân biệt hoa thường khi không khớp đúng chữ
        Assert.Equal(4u, c.Find(null, "product")!.Oid); // tên duy nhất dù ngoài search_path
        Assert.Null(c.Find(null, "nothing"));
        Assert.Equal("customer", c.NameFor(c.Table(1)));
        Assert.Equal("khac.customer", c.NameFor(c.Table(8)));
        Assert.Equal("master.product", c.NameFor(c.Table(4)));
        Assert.Equal("product", Shop("public", "master").NameFor(c.Table(4)));
        Assert.Equal(5, c.ForeignKeys.Count); // bỏ khoá trỏ tới bảng không đọc được
        Assert.Equal(3, c.LinksOf(c.Table(2)).Count);
        Assert.Single(c.LinksOf(c.Table(7))); // tự tham chiếu: 1 lần
    }

    [Fact]
    public void Alias_uses_initials_and_avoids_duplicates_and_keywords()
    {
        Assert.Equal("oi", SqlCatalog.MakeAlias("order_item", []));
        Assert.Equal("c", SqlCatalog.MakeAlias("customer", []));
        Assert.Equal("c2", SqlCatalog.MakeAlias("coupon", ["c"]));
        Assert.Equal("tmh", SqlCatalog.MakeAlias("T_MA_HINMOKU", []));
        Assert.Equal("on2", SqlCatalog.MakeAlias("order_number", [])); // "on" là từ khoá
        Assert.Equal("t", SqlCatalog.MakeAlias("123", []));
    }

    [Fact]
    public void Dot_after_alias_lists_columns_with_type_and_comment()
    {
        var r = At("SELECT o.| FROM orders o JOIN customer c ON c.customer_id = o.customer_id")!;
        Assert.Equal(["order_id", "customer_id", "coupon_code", "total"], r.Items.Select(i => i.Label));
        Assert.Equal("integer · PK · Mã đơn", r.Items[0].Detail);
        Assert.Equal(0, r.Length);

        r = At("SELECT c.cus| FROM orders o JOIN customer c ON true")!;
        Assert.Equal(["customer_id", "customer_name"], r.Items.Select(i => i.Label));
        Assert.Equal(3, r.Length);
        Assert.Equal("SELECT c.".Length, r.Start);

        // tên bảng không bí danh, "AS" bí danh, bảng có schema
        Assert.Equal("customer_id", At("SELECT customer.| FROM customer")!.Items[0].Label);
        Assert.Equal("product_id", At("SELECT p.| FROM master.product AS p")!.Items[0].Label);
        // tên schema → bảng của schema
        Assert.Equal(["product"], At("SELECT * FROM master.|")!.Items.Select(i => i.Label));
    }

    [Fact]
    public void After_from_suggests_tables_with_alias()
    {
        var r = At("SELECT * FROM ord|")!;
        Assert.Equal("orders", r.Items[0].Label);
        Assert.Equal("orders o", r.Items[0].Insert);
        Assert.Contains(r.Items, i => i.Label == "order_item" && i.Insert == "order_item oi");
        Assert.Contains(r.Items, i => i.Kind == CompletionKind.View && i.Label == "v_order_summary"); // khớp phần giữa tên
        // dấu phẩy trong FROM = thêm bảng, bí danh không trùng bí danh đã có
        r = At("SELECT * FROM customer c, cou|")!;
        Assert.Equal("coupon c2", Assert.Single(r.Items, i => i.Label == "coupon").Insert);
        // tìm theo chú thích
        Assert.Contains(At("SELECT * FROM Khách|")!.Items, i => i.Label == "customer");
    }

    [Fact]
    public void After_join_suggests_foreign_key_joins_first()
    {
        var r = At("SELECT * FROM orders o JOIN |")!;
        var joins = r.Items.Where(i => i.Kind == CompletionKind.Join).Select(i => i.Insert).ToList();
        Assert.Equal(
        [
            "coupon c ON c.coupon_code = o.coupon_code", // bảng cha trước (theo tên), mỗi gợi ý tự đặt bí danh - chỉ tránh bí danh đã có trong câu
            "customer c ON c.customer_id = o.customer_id",
            "order_item oi ON oi.order_id = o.order_id", // bảng con sau
        ], joins);
        Assert.Equal(CompletionKind.Join, r.Items[0].Kind);
        Assert.Contains(r.Items, i => i.Kind == CompletionKind.Table && i.Label == "employee"); // sau JOIN vẫn có mọi bảng

        // bảng đã có trong câu thì không gợi ý lại; khoá nhiều bước + khác schema
        r = At("select * from order_item oi left join orders o on o.order_id = oi.order_id join |")!;
        joins = r.Items.Where(i => i.Kind == CompletionKind.Join).Select(i => i.Insert).ToList();
        Assert.Contains("master.product p ON p.product_id = oi.product_id", joins);
        Assert.Contains("customer c ON c.customer_id = o.customer_id", joins);
        Assert.DoesNotContain(joins, j => j.StartsWith("orders", StringComparison.Ordinal));
        // gõ dở tên bảng sau JOIN thì lọc
        Assert.All(At("SELECT * FROM orders o JOIN cus|")!.Items, i => Assert.Contains("cus", i.Label, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void After_on_suggests_conditions_for_last_joined_table()
    {
        var r = At("SELECT * FROM orders o JOIN order_item i ON |")!;
        Assert.Equal("i.order_id = o.order_id", Assert.Single(r.Items).Insert);
    }

    [Fact]
    public void Elsewhere_lists_columns_of_tables_in_statement_then_aliases_and_tables()
    {
        var r = At("SELECT | FROM orders o JOIN customer c ON c.customer_id = o.customer_id")!;
        Assert.Equal("o.order_id", r.Items[0].Label);
        Assert.Contains(r.Items, i => i.Kind == CompletionKind.Alias && i.Label == "c");
        Assert.Contains(r.Items, i => i.Kind == CompletionKind.Table && i.Label == "coupon");
        // 1 bảng: cột không cần bí danh; chỉ xét câu chứa con trỏ
        r = At("SELECT * FROM customer; SELECT tot| FROM orders; SELECT 1 FROM coupon")!;
        Assert.Equal("total", r.Items[0].Label);
        Assert.DoesNotContain(r.Items, i => i.Label == "customer_name");
    }

    [Fact]
    public void No_suggestion_inside_string_or_comment()
    {
        Assert.Null(At("SELECT 'o.|' FROM orders o"));
        Assert.Null(At("SELECT * FROM orders o -- o.|"));
        Assert.Null(At("SELECT /* o.| */ 1"));
        Assert.Null(At("SELECT 'abc|"));
        Assert.NotNull(At("SELECT 'a' || o.| FROM orders o"));
        Assert.NotNull(At("-- chú thích\nSELECT o.| FROM orders o"));
        Assert.NotNull(At("SELECT /* x */ o.| FROM orders o"));
        Assert.True(SqlCompletion.InsideStringOrComment("SELECT \"Tên", 10));
        Assert.False(SqlCompletion.InsideStringOrComment("SELECT \"Tên\" ", 12));
    }

    [Fact]
    public void Planner_lists_both_directions_and_builds_select()
    {
        var c = Shop();
        var p = new JoinPlanner(c, c.Table(2)); // orders
        Assert.Equal("o", p.RootAlias);
        var candidates = p.Candidates();
        Assert.Equal(["coupon", "customer", "order_item"], candidates.Select(x => x.Table.Name)); // bảng cha trước, theo tên
        Assert.Equal("orders.customer_id → customer", p.Describe(candidates[1]));
        Assert.Equal("order_item.order_id → orders (bảng con)", p.Describe(candidates[2]));

        var customer = p.Add(candidates[1]);
        var coupon = p.Add(candidates[0]);
        var items = p.Add(candidates[2]);
        Assert.False(customer.Left);  // NOT NULL lên bảng cha
        Assert.True(coupon.Left);     // khoá cho phép NULL
        Assert.True(items.Left);      // xuống bảng con
        // đi tiếp từ order_item: lên product (khác schema), không quay về orders qua đúng khoá vừa đi
        var next = p.Candidates();
        Assert.Equal(["product"], next.Select(x => x.Table.Name));
        var product = p.Add(next[0]);
        Assert.True(product.Left); // sau LEFT JOIN thì các bước nối tiếp cũng LEFT
        Assert.Equal("p", product.Alias);

        Assert.Equal("""
            SELECT
                o.order_id,
                o.customer_id,
                o.coupon_code,
                o.total,
                c.customer_id,
                c.customer_name,
                c.email,
                c2.coupon_code,
                oi.order_id,
                oi.line_no,
                oi.product_id,
                oi.quantity,
                p.product_id,
                p.product_name
            FROM orders o
                JOIN customer c ON c.customer_id = o.customer_id
                LEFT JOIN coupon c2 ON c2.coupon_code = o.coupon_code
                LEFT JOIN order_item oi ON oi.order_id = o.order_id
                LEFT JOIN master.product p ON p.product_id = oi.product_id;
            """.ReplaceLineEndings("\n"), p.Sql(false));
        Assert.Contains("o.order_id AS \"Mã đơn\",", p.Sql(true), StringComparison.Ordinal);
        Assert.Contains("    o.customer_id,", p.Sql(true), StringComparison.Ordinal); // không chú thích: giữ tên

        // bỏ order_item → bỏ cả product nối tiếp từ nó; order_item lại thành lựa chọn
        p.Remove(items);
        Assert.Equal(["customer", "coupon"], p.Steps.Select(s => s.Link.Table.Name));
        Assert.Contains(p.Candidates(), x => x.Table.Name == "order_item");
        Assert.DoesNotContain("product", p.Sql(false), StringComparison.Ordinal);
    }

    [Fact]
    public void Planner_handles_self_reference_and_multi_column_keys()
    {
        var c = Shop();
        var p = new JoinPlanner(c, c.Table(7)); // employee.manager_id → employee
        var both = p.Candidates();
        Assert.Equal(2, both.Count); // lên quản lý + xuống nhân viên dưới quyền
        var manager = p.Add(both.Single(x => x.ParentHoldsFk));
        Assert.Equal("e2", manager.Alias);
        Assert.Contains("LEFT JOIN employee e2 ON e2.emp_id = e.manager_id", p.Sql(false), StringComparison.Ordinal);
        // từ e2 đi tiếp lên được (quản lý của quản lý), không quay xuống e qua đúng khoá vừa đi
        Assert.Single(p.Candidates(), x => x.Parent == 1);

        var fk = new CatForeignKey("k", 1, ["a", "b"], 2, ["x", "y"], false);
        Assert.Equal("t.x = s.a AND t.y = s.b", JoinPlanner.OnCondition(fk, true, "t", "s"));
        Assert.Equal("t.a = s.x AND t.b = s.y", JoinPlanner.OnCondition(fk, false, "t", "s"));
    }
}

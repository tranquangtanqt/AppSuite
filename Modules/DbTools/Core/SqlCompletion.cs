namespace DbTools.Core;

public enum CompletionKind
{
    Table,
    View,
    Column,
    Alias,
    Join,
    Condition,
    Schema,
}

/// <summary>1 dòng gợi ý: <see cref="Label"/> hiện trong danh sách, <see cref="Insert"/> chèn thay cho chữ đang gõ.</summary>
public sealed record CompletionItem(CompletionKind Kind, string Label, string Detail, string Insert)
{
    public string KindText => Kind switch
    {
        CompletionKind.Table => "bảng",
        CompletionKind.View => "view",
        CompletionKind.Column => "cột",
        CompletionKind.Alias => "bí danh",
        CompletionKind.Join => "JOIN",
        CompletionKind.Condition => "ON",
        _ => "schema",
    };
}

/// <summary>Gợi ý tại con trỏ: thay đoạn [<see cref="Start"/>, <see cref="Start"/> + <see cref="Length"/>) bằng mục được chọn.</summary>
public sealed record CompletionResult(int Start, int Length, IReadOnlyList<CompletionItem> Items);

/// <summary>Bảng được nhắc trong câu (FROM / JOIN / UPDATE / INTO ...) + bí danh (không có = tên bảng).</summary>
public sealed record TableRef(CatTable Table, string Alias, bool HasAlias, int Offset);

/// <summary>
/// Gợi ý tên ở ô soạn Chạy SQL (Ctrl+Space, tự bật sau dấu chấm). Chỉ xét câu chứa con trỏ (tách bằng ;). Không gợi ý trong
/// chuỗi / chú thích. Ngữ cảnh: "x." → cột của bí danh / bảng x (hoặc bảng của schema x); sau JOIN → bảng nối được theo khoá
/// ngoại với các bảng đã có (chèn cả bí danh + ON), rồi mọi bảng; sau ON → điều kiện nối theo khoá ngoại; sau FROM / , trong FROM /
/// UPDATE / INTO → bảng (chèn kèm bí danh); chỗ khác → cột của các bảng trong câu, bí danh, rồi bảng.
/// </summary>
public static class SqlCompletion
{
    public const int MaxItems = 200;

    private static readonly HashSet<string> ClauseEnd = new(StringComparer.Ordinal)
    {
        "where", "group", "order", "having", "limit", "offset", "union", "except", "intersect", "window", "returning", "set",
        "values", "select", "fetch", "for", "on", "using",
    };

    private static readonly HashSet<string> TableStart = new(StringComparer.Ordinal) { "from", "update", "into", "table", "join" };

    public static CompletionResult? Suggest(string text, int caret, SqlCatalog catalog)
    {
        caret = Math.Clamp(caret, 0, text.Length);
        if (InsideStringOrComment(text, caret))
        {
            return null;
        }
        var (stmtStart, stmtEnd) = StatementAround(text, caret);
        var start = caret;
        while (start > stmtStart && SqlSplitter.IsIdentChar(text[start - 1]))
        {
            start--;
        }
        var prefix = text[start..caret];
        var tokens = SqlLexer.Tokenize(text[stmtStart..stmtEnd]);
        var refs = TableRefs(tokens, catalog, stmtStart, start);

        // "x." → cột / bảng của schema
        if (start > stmtStart && text[start - 1] == '.')
        {
            var qualifier = Qualifier(text, start - 1, stmtStart);
            if (qualifier is null)
            {
                return null;
            }
            var items = new List<CompletionItem>();
            var table = refs.FirstOrDefault(r => r.Alias.Equals(qualifier, StringComparison.OrdinalIgnoreCase))?.Table
                ?? catalog.Find(null, qualifier);
            if (table is not null)
            {
                items.AddRange(table.Columns.Select(c => ColumnItem(c, PgSql.QuoteIdentIfNeeded(c.Name), PgSql.QuoteIdentIfNeeded(c.Name))));
            }
            else
            {
                items.AddRange(catalog.Tables.Where(t => t.Schema.Equals(qualifier, StringComparison.OrdinalIgnoreCase))
                    .Select(t => TableItem(t, PgSql.QuoteIdentIfNeeded(t.Name))));
            }
            return Result(start, prefix, items);
        }

        var previous = tokens.LastOrDefault(t => t.Offset + stmtStart < start);
        var inFrom = InFromClause(tokens, stmtStart, start);
        var used = refs.Select(r => r.Alias).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var list = new List<CompletionItem>();
        if (previous.IsWord("join"))
        {
            list.AddRange(JoinItems(refs, catalog, used));
            list.AddRange(TableItems(catalog, used));
        }
        else if (previous.IsWord("on") && refs.Count >= 2)
        {
            list.AddRange(ConditionItems(refs, catalog));
        }
        else if (previous.Kind == SqlTokenKind.Word && TableStart.Contains(previous.Value) || previous.IsSymbol(',') && inFrom)
        {
            list.AddRange(TableItems(catalog, used));
        }
        else
        {
            var qualify = refs.Count > 1;
            foreach (var r in refs)
            {
                list.AddRange(r.Table.Columns.Select(c =>
                {
                    var name = PgSql.QuoteIdentIfNeeded(c.Name);
                    var full = qualify ? $"{r.Alias}.{name}" : name;
                    return ColumnItem(c, full, full);
                }));
            }
            list.AddRange(refs.Where(r => r.HasAlias).Select(r => new CompletionItem(CompletionKind.Alias, r.Alias,
                $"{catalog.NameFor(r.Table)}{Comment(r.Table.Comment)}", r.Alias)));
            list.AddRange(catalog.Tables.Select(t => TableItem(t, catalog.NameFor(t))));
        }
        return Result(start, prefix, list);
    }

    private static CompletionResult Result(int start, string prefix, List<CompletionItem> items)
    {
        var filtered = prefix.Length == 0 ? items
            : items.Where(i => i.Label.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) || NamePart(i.Label).StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                .Concat(items.Where(i => !i.Label.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                    && !NamePart(i.Label).StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
                    && (i.Label.Contains(prefix, StringComparison.OrdinalIgnoreCase) || i.Detail.Contains(prefix, StringComparison.OrdinalIgnoreCase))))
                .ToList();
        var distinct = filtered.DistinctBy(i => (i.Kind, i.Label, i.Insert)).Take(MaxItems).ToList();
        return new CompletionResult(start, prefix.Length, distinct);
    }

    /// <summary>Phần sau dấu chấm cuối (o.order_id → order_id) để gõ "ord" vẫn khớp.</summary>
    private static string NamePart(string label) => label[(label.LastIndexOf('.') + 1)..];

    private static string Comment(string comment)
    {
        var first = comment.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.Trim();
        return string.IsNullOrEmpty(first) ? string.Empty : " · " + first;
    }

    private static CompletionItem ColumnItem(CatColumn c, string label, string insert) =>
        new(CompletionKind.Column, label, c.Type + (c.IsPrimaryKey ? " · PK" : c.NotNull ? " · NOT NULL" : string.Empty) + Comment(c.Comment), insert);

    private static CompletionItem TableItem(CatTable t, string insert) =>
        new(t.IsView ? CompletionKind.View : CompletionKind.Table, insert, t.QualifiedName + Comment(t.Comment), insert);

    /// <summary>Bảng sau FROM / JOIN: chèn kèm bí danh để gõ "x." gợi ý được ngay.</summary>
    private static IEnumerable<CompletionItem> TableItems(SqlCatalog catalog, ICollection<string> used) =>
        catalog.Tables.Select(t =>
        {
            var name = catalog.NameFor(t);
            return new CompletionItem(t.IsView ? CompletionKind.View : CompletionKind.Table, name, t.QualifiedName + Comment(t.Comment),
                $"{name} {SqlCatalog.MakeAlias(t.Name, used)}");
        });

    /// <summary>Sau JOIN: bảng nối được theo khoá ngoại với các bảng đã có trong câu (bỏ bảng đã có), chèn "bảng bí_danh ON ...".
    /// Bảng cha trước, bảng con sau, cùng nhóm theo tên bảng.</summary>
    private static IEnumerable<CompletionItem> JoinItems(List<TableRef> refs, SqlCatalog catalog, ICollection<string> used)
    {
        var present = refs.Select(r => r.Table.Oid).ToHashSet();
        var links =
            from r in refs
            from d in JoinPlanner.Directions(catalog, r.Table)
            let target = catalog.Table(d.ParentHoldsFk ? d.Fk.ToOid : d.Fk.FromOid)
            where !present.Contains(target.Oid)
            orderby d.ParentHoldsFk descending, target.Name, target.Schema, d.Fk.Name
            select (r, d.Fk, d.ParentHoldsFk, target);
        foreach (var (r, fk, holds, target) in links)
        {
            var name = catalog.NameFor(target);
            var alias = SqlCatalog.MakeAlias(target.Name, used);
            var on = JoinPlanner.OnCondition(fk, holds, alias, r.Alias);
            yield return new CompletionItem(CompletionKind.Join, $"{name} {alias} ON {on}",
                $"{(holds ? "bảng cha" : "bảng con")} của {r.Alias} · {fk.Name}{Comment(target.Comment)}", $"{name} {alias} ON {on}");
        }
    }

    /// <summary>Sau ON: điều kiện nối bảng vừa JOIN (bảng nhắc cuối trước con trỏ) với các bảng khác trong câu.</summary>
    private static IEnumerable<CompletionItem> ConditionItems(List<TableRef> refs, SqlCatalog catalog)
    {
        var last = refs.MaxBy(r => r.Offset)!;
        foreach (var r in refs.Where(r => !ReferenceEquals(r, last)))
        {
            foreach (var (fk, holds) in JoinPlanner.Directions(catalog, last.Table))
            {
                var other = holds ? fk.ToOid : fk.FromOid;
                if (other != r.Table.Oid)
                {
                    continue;
                }
                var on = JoinPlanner.OnCondition(fk, holds, last.Alias, r.Alias);
                yield return new CompletionItem(CompletionKind.Condition, on, fk.Name, on);
            }
        }
    }

    /// <summary>Đọc tên trước dấu chấm tại <paramref name="dot"/> (tên thường hoặc "..."); null nếu không phải tên.</summary>
    private static string? Qualifier(string text, int dot, int min)
    {
        var end = dot;
        if (end > min && text[end - 1] == '"')
        {
            var open = text.LastIndexOf('"', end - 2);
            return open >= min ? text[(open + 1)..(end - 1)].Replace("\"\"", "\"") : null;
        }
        var start = end;
        while (start > min && SqlSplitter.IsIdentChar(text[start - 1]))
        {
            start--;
        }
        return start < end ? text[start..end] : null;
    }

    /// <summary>Đang ở trong FROM (sau FROM, chưa tới WHERE / GROUP ...) - để dấu phẩy là "thêm bảng".</summary>
    private static bool InFromClause(List<SqlToken> tokens, int stmtStart, int before)
    {
        var inFrom = false;
        var depth = 0;
        foreach (var t in tokens)
        {
            if (t.Offset + stmtStart >= before)
            {
                break;
            }
            if (t.IsSymbol('('))
            {
                depth++;
            }
            else if (t.IsSymbol(')'))
            {
                depth = Math.Max(0, depth - 1);
            }
            else if (depth == 0 && t.IsWord("from"))
            {
                inFrom = true;
            }
            else if (depth == 0 && t.Kind == SqlTokenKind.Word && ClauseEnd.Contains(t.Value) && t.Value != "on" && t.Value != "using")
            {
                inFrom = false;
            }
        }
        return inFrom;
    }

    /// <summary>
    /// Bảng nhắc trong câu: tên sau FROM / JOIN / UPDATE / INTO / TABLE, sau dấu phẩy trong FROM; [schema.]tên [AS] bí_danh. Bỏ
    /// chữ đang gõ (từ <paramref name="typing"/>) để "FROM orders o JOIN cus|" không coi "cus" là bảng.
    /// </summary>
    public static List<TableRef> TableRefs(List<SqlToken> tokens, SqlCatalog catalog, int stmtStart, int typing)
    {
        var refs = new List<TableRef>();
        var inFrom = false;
        for (var i = 0; i < tokens.Count; i++)
        {
            var t = tokens[i];
            if (t.IsWord("from"))
            {
                inFrom = true;
            }
            else if (t.Kind == SqlTokenKind.Word && ClauseEnd.Contains(t.Value) && t.Value is not ("on" or "using"))
            {
                inFrom = false;
            }
            var starts = t.Kind == SqlTokenKind.Word && TableStart.Contains(t.Value) || t.IsSymbol(',') && inFrom;
            if (!starts || i + 1 >= tokens.Count || !tokens[i + 1].IsName || tokens[i + 1].Offset + stmtStart == typing)
            {
                continue;
            }
            var j = i + 1;
            string? schema = null;
            var name = tokens[j].Value;
            if (j + 2 < tokens.Count && tokens[j + 1].IsSymbol('.') && tokens[j + 2].IsName)
            {
                schema = name;
                name = tokens[j + 2].Value;
                j += 2;
            }
            if (catalog.Find(schema, name) is not { } table)
            {
                continue;
            }
            var k = j + 1;
            if (k < tokens.Count && tokens[k].IsWord("as"))
            {
                k++;
            }
            var hasAlias = k < tokens.Count && tokens[k].IsName && tokens[k].Offset + stmtStart != typing
                && !(tokens[k].Kind == SqlTokenKind.Word && (SqlCatalog.AliasKeywords.Contains(tokens[k].Value) || ClauseEnd.Contains(tokens[k].Value)));
            refs.Add(new TableRef(table, hasAlias ? tokens[k].Value : table.Name, hasAlias, tokens[i + 1].Offset + stmtStart));
        }
        return refs;
    }

    /// <summary>Câu chứa con trỏ: từ sau dấu ; trước đó tới dấu ; kế tiếp (bỏ ; trong chuỗi / chú thích / $$).</summary>
    private static (int Start, int End) StatementAround(string text, int caret)
    {
        var start = 0;
        foreach (var t in SqlLexer.Tokenize(text))
        {
            if (!t.IsSymbol(';'))
            {
                continue;
            }
            if (t.Offset < caret)
            {
                start = t.Offset + 1;
            }
            else
            {
                return (start, t.Offset);
            }
        }
        return (start, text.Length);
    }

    /// <summary>Con trỏ nằm trong '...' / "..." chưa đóng hoặc trong chú thích.</summary>
    public static bool InsideStringOrComment(string s, int caret)
    {
        var i = 0;
        while (i < caret)
        {
            int end;
            bool open; // chưa đóng tới hết văn bản
            if (SqlSplitter.IsLineComment(s, i))
            {
                end = SqlSplitter.SkipLineComment(s, i);
                open = true; // con trỏ ở cuối dòng chú thích vẫn là trong chú thích
            }
            else if (SqlSplitter.IsBlockComment(s, i))
            {
                end = SqlSplitter.SkipBlockComment(s, i);
                open = end - i < 4 || !s[..end].EndsWith("*/", StringComparison.Ordinal);
            }
            else if (s[i] is '\'' or '"')
            {
                end = s[i] == '\'' ? SqlSplitter.SkipQuoted(s, i, SqlSplitter.IsEscapeString(s, i)) : SqlSplitter.SkipDoubleQuoted(s, i);
                open = end - i < 2 || s[end - 1] != s[i];
            }
            else
            {
                i++;
                continue;
            }
            if (caret < end || caret == end && open)
            {
                return true;
            }
            i = end;
        }
        return false;
    }
}

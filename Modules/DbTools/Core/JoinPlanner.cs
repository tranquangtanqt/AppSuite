using System.Text;

namespace DbTools.Core;

/// <summary>
/// 1 cách nối từ bảng đã có (nút <see cref="Parent"/>: 0 = bảng gốc, i = bước thứ i) sang bảng <see cref="Table"/> qua khoá
/// ngoại <see cref="Fk"/>. <see cref="ParentHoldsFk"/>: bảng đã có giữ cột khoá ngoại (đi lên bảng cha); false: bảng mới giữ
/// (đi xuống bảng con, 1 dòng cha → nhiều dòng con).
/// </summary>
public sealed record JoinCandidate(int Parent, CatForeignKey Fk, bool ParentHoldsFk, CatTable Table);

public sealed record JoinStep(JoinCandidate Link, string Alias, bool Left);

/// <summary>
/// Dựng SELECT từ 1 bảng gốc + các bảng nối theo khoá ngoại (trang Thông tin DB → Dựng SELECT). Tick 1 bảng thì các bảng nối với
/// nó cũng thành lựa chọn (đi nhiều bước). Kiểu JOIN: đi lên bảng cha qua khoá ngoại NOT NULL → JOIN; khoá ngoại cho phép NULL
/// hoặc đi xuống bảng con → LEFT JOIN (không làm mất dòng của bảng đã có); sau 1 LEFT JOIN thì các bước nối tiếp cũng LEFT.
/// </summary>
public sealed class JoinPlanner
{
    private readonly SqlCatalog _catalog;
    private readonly List<JoinStep> _steps = [];

    public JoinPlanner(SqlCatalog catalog, CatTable root)
    {
        _catalog = catalog;
        Root = root;
        RootAlias = SqlCatalog.MakeAlias(root.Name, []);
    }

    public CatTable Root { get; }

    public string RootAlias { get; }

    public IReadOnlyList<JoinStep> Steps => _steps;

    public CatTable TableOf(int node) => node == 0 ? Root : _steps[node - 1].Link.Table;

    public string AliasOf(int node) => node == 0 ? RootAlias : _steps[node - 1].Alias;

    private bool IsLeft(int node) => node > 0 && _steps[node - 1].Left;

    /// <summary>Các cách nối chưa chọn, theo thứ tự nút (bảng gốc trước). Bỏ đường quay lại đúng khoá ngoại vừa đi tới nút đó.</summary>
    public List<JoinCandidate> Candidates()
    {
        var result = new List<JoinCandidate>();
        for (var node = 0; node <= _steps.Count; node++)
        {
            var table = TableOf(node);
            var came = node == 0 ? null : _steps[node - 1].Link;
            // bảng cha trước, bảng con sau, cùng nhóm theo tên bảng (giống gợi ý JOIN ở Chạy SQL)
            foreach (var (fk, holds) in Directions(_catalog, table).OrderByDescending(d => d.ParentHoldsFk)
                .ThenBy(d => _catalog.Table(d.ParentHoldsFk ? d.Fk.ToOid : d.Fk.FromOid).Name, StringComparer.Ordinal).ThenBy(d => d.Fk.Name, StringComparer.Ordinal))
            {
                if (came is not null && ReferenceEquals(came.Fk, fk) && came.ParentHoldsFk != holds)
                {
                    continue; // đi ngược về bảng vừa tới
                }
                if (_steps.Any(s => s.Link.Parent == node && ReferenceEquals(s.Link.Fk, fk) && s.Link.ParentHoldsFk == holds))
                {
                    continue; // đã chọn
                }
                result.Add(new JoinCandidate(node, fk, holds, _catalog.Table(holds ? fk.ToOid : fk.FromOid)));
            }
        }
        return result;
    }

    /// <summary>Mỗi khoá ngoại 1 hoặc 2 hướng (khoá tự tham chiếu: cả lên cha lẫn xuống con).</summary>
    internal static IEnumerable<(CatForeignKey Fk, bool ParentHoldsFk)> Directions(SqlCatalog catalog, CatTable table)
    {
        foreach (var fk in catalog.LinksOf(table))
        {
            if (fk.FromOid == table.Oid)
            {
                yield return (fk, true);
            }
            if (fk.ToOid == table.Oid)
            {
                yield return (fk, false);
            }
        }
    }

    public JoinStep Add(JoinCandidate candidate)
    {
        var used = Enumerable.Range(0, _steps.Count + 1).Select(AliasOf).ToHashSet();
        var left = IsLeft(candidate.Parent) || !candidate.ParentHoldsFk || candidate.Fk.Nullable;
        var step = new JoinStep(candidate, SqlCatalog.MakeAlias(candidate.Table.Name, used), left);
        _steps.Add(step);
        return step;
    }

    /// <summary>Bỏ 1 bước và mọi bước nối tiếp từ nó.</summary>
    public void Remove(JoinStep step)
    {
        var index = _steps.IndexOf(step);
        if (index < 0)
        {
            return;
        }
        var removed = new HashSet<int> { index + 1 };
        for (var i = index + 1; i < _steps.Count; i++)
        {
            if (removed.Contains(_steps[i].Link.Parent))
            {
                removed.Add(i + 1);
            }
        }
        var keep = new List<JoinStep>();
        var renumber = new Dictionary<int, int> { [0] = 0 };
        for (var i = 0; i < _steps.Count; i++)
        {
            if (removed.Contains(i + 1))
            {
                continue;
            }
            var s = _steps[i];
            keep.Add(s with { Link = s.Link with { Parent = renumber[s.Link.Parent] } });
            renumber[i + 1] = keep.Count;
        }
        _steps.Clear();
        _steps.AddRange(keep);
    }

    /// <summary>Điều kiện ON: đủ mọi cặp cột của khoá ngoại, bảng mới viết trước.</summary>
    public static string OnCondition(CatForeignKey fk, bool parentHoldsFk, string newAlias, string parentAlias)
    {
        var (mine, theirs) = parentHoldsFk ? (fk.ToColumns, fk.FromColumns) : (fk.FromColumns, fk.ToColumns);
        return string.Join(" AND ", mine.Select((c, i) =>
            $"{newAlias}.{PgSql.QuoteIdentIfNeeded(c)} = {parentAlias}.{PgSql.QuoteIdentIfNeeded(theirs[i])}"));
    }

    /// <summary>Mô tả 1 cách nối cho danh sách chọn, vd "orders.customer_id → customer" / "order_item.order_id → orders (bảng con)".</summary>
    public string Describe(JoinCandidate c)
    {
        var from = _catalog.Table(c.Fk.FromOid);
        var to = _catalog.Table(c.Fk.ToOid);
        var arrow = $"{_catalog.NameFor(from)}.{string.Join(", ", c.Fk.FromColumns)} → {_catalog.NameFor(to)}";
        return c.ParentHoldsFk ? arrow : arrow + " (bảng con)";
    }

    /// <summary>Câu SELECT liệt kê đủ cột từng bảng (alias.cột); <paramref name="commentNames"/>: cột có chú thích thì AS "chú thích".</summary>
    public string Sql(bool commentNames)
    {
        var columns = new List<string>();
        for (var node = 0; node <= _steps.Count; node++)
        {
            var alias = AliasOf(node);
            foreach (var col in TableOf(node).Columns)
            {
                var text = $"{alias}.{PgSql.QuoteIdentIfNeeded(col.Name)}";
                var label = col.Comment.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.Trim();
                columns.Add(commentNames && !string.IsNullOrEmpty(label) ? $"{text} AS {PgSql.QuoteIdent(label)}" : text);
            }
        }
        var sb = new StringBuilder("SELECT\n");
        sb.Append(string.Join(",\n", columns.Select(c => "    " + c)));
        sb.Append($"\nFROM {_catalog.NameFor(Root)} {RootAlias}");
        foreach (var s in _steps)
        {
            sb.Append($"\n    {(s.Left ? "LEFT JOIN" : "JOIN")} {_catalog.NameFor(s.Link.Table)} {s.Alias} ON "
                + OnCondition(s.Link.Fk, s.Link.ParentHoldsFk, s.Alias, AliasOf(s.Link.Parent)));
        }
        return sb.Append(';').ToString();
    }
}

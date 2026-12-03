namespace DbTools.Core;

public sealed record CatColumn(string Name, string Type, bool NotNull, bool IsPrimaryKey, string Comment);

/// <summary>1 bảng / view trong danh mục gợi ý. <paramref name="Kind"/>: r, p, f (bảng), v, m (view).</summary>
public sealed record CatTable(uint Oid, string Schema, string Name, string Kind, string Comment, IReadOnlyList<CatColumn> Columns)
{
    public bool IsView => Kind is "v" or "m";

    public string QualifiedName => $"{PgSql.QuoteIdentIfNeeded(Schema)}.{PgSql.QuoteIdentIfNeeded(Name)}";
}

/// <summary>Khoá ngoại: cột <see cref="FromColumns"/> của bảng From tham chiếu <see cref="ToColumns"/> của bảng To (cùng thứ tự).
/// <see cref="Nullable"/> = có cột khoá ngoại cho phép NULL.</summary>
public sealed record CatForeignKey(string Name, uint FromOid, IReadOnlyList<string> FromColumns, uint ToOid, IReadOnlyList<string> ToColumns, bool Nullable);

/// <summary>
/// Tên bảng / view / cột / chú thích / khoá ngoại của 1 database (đọc 1 lần, dùng cho gợi ý ở Chạy SQL và Dựng SELECT).
/// <see cref="SearchPath"/> = các schema theo thứ tự tìm của kết nối: bảng thuộc schema tìm thấy trước thì viết không cần schema.
/// </summary>
public sealed class SqlCatalog
{
    private readonly Dictionary<uint, CatTable> _byOid;
    private readonly Dictionary<uint, List<CatForeignKey>> _links = [];

    public SqlCatalog(IReadOnlyList<CatTable> tables, IReadOnlyList<CatForeignKey> foreignKeys, IReadOnlyList<string> searchPath)
    {
        Tables = tables;
        SearchPath = searchPath;
        _byOid = tables.ToDictionary(t => t.Oid);
        ForeignKeys = foreignKeys.Where(k => _byOid.ContainsKey(k.FromOid) && _byOid.ContainsKey(k.ToOid)).ToList();
        foreach (var k in ForeignKeys)
        {
            Link(k.FromOid, k);
            if (k.ToOid != k.FromOid)
            {
                Link(k.ToOid, k);
            }
        }
    }

    private void Link(uint oid, CatForeignKey k)
    {
        if (!_links.TryGetValue(oid, out var list))
        {
            _links[oid] = list = [];
        }
        list.Add(k);
    }

    public IReadOnlyList<CatTable> Tables { get; }

    public IReadOnlyList<CatForeignKey> ForeignKeys { get; }

    public IReadOnlyList<string> SearchPath { get; }

    public CatTable Table(uint oid) => _byOid[oid];

    /// <summary>Khoá ngoại có bảng này ở 1 trong 2 đầu.</summary>
    public IReadOnlyList<CatForeignKey> LinksOf(CatTable table) => _links.GetValueOrDefault(table.Oid) ?? [];

    /// <summary>
    /// Bảng theo tên như viết trong câu. Không ghi schema → theo thứ tự <see cref="SearchPath"/>, không có thì bảng duy nhất mang
    /// tên đó ở schema khác. So đúng chữ trước, không thấy mới so không phân biệt hoa / thường.
    /// </summary>
    public CatTable? Find(string? schema, string name)
    {
        foreach (var comparison in new[] { StringComparison.Ordinal, StringComparison.OrdinalIgnoreCase })
        {
            var matches = Tables.Where(t => t.Name.Equals(name, comparison)
                && (schema is null || t.Schema.Equals(schema, comparison))).ToList();
            if (matches.Count == 0)
            {
                continue;
            }
            if (schema is not null || matches.Count == 1)
            {
                return matches[0];
            }
            foreach (var s in SearchPath)
            {
                if (matches.FirstOrDefault(t => t.Schema == s) is { } inPath)
                {
                    return inPath;
                }
            }
            return null; // trùng tên ở nhiều schema ngoài search_path: không đoán
        }
        return null;
    }

    /// <summary>Tên viết vào câu: bỏ schema khi viết không schema vẫn ra đúng bảng này.</summary>
    public string NameFor(CatTable table) =>
        SearchPath.Contains(table.Schema) && Find(null, table.Name)?.Oid == table.Oid
            ? PgSql.QuoteIdentIfNeeded(table.Name)
            : table.QualifiedName;

    /// <summary>Bí danh ngắn từ chữ đầu mỗi phần của tên (order_item → oi, customer → c), tránh trùng / từ khoá: thêm số.</summary>
    public static string MakeAlias(string tableName, ICollection<string> used)
    {
        var parts = tableName.ToLowerInvariant().Split(['_', ' ', '$'], StringSplitOptions.RemoveEmptyEntries);
        var letters = new string(parts.Select(p => p[0]).Where(char.IsAsciiLetterLower).ToArray());
        var alias = letters.Length > 0 ? letters : "t";
        if (!used.Contains(alias) && !AliasKeywords.Contains(alias) && PgSql.QuoteIdentIfNeeded(alias) == alias)
        {
            return alias;
        }
        for (var n = 2; ; n++)
        {
            if (!used.Contains(alias + n))
            {
                return alias + n;
            }
        }
    }

    /// <summary>Từ không dùng làm bí danh được (không cần "..." nhưng là từ khoá hay gặp sau tên bảng).</summary>
    internal static readonly HashSet<string> AliasKeywords = new(StringComparer.Ordinal)
    {
        "as", "at", "by", "if", "is", "of", "on", "or", "to", "in", "do", "and", "asc", "end", "for", "not", "set", "all", "any",
        "join", "left", "right", "full", "inner", "outer", "cross", "natural", "where", "group", "order", "having", "limit", "offset",
        "union", "except", "intersect", "using", "window", "values", "returning", "lateral", "from", "select", "with", "into", "only",
    };
}

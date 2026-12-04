using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace DbTools.Core;

/// <summary>Loại 1 dòng nhật ký server (ô lọc trên trang Nhật ký server).</summary>
public enum LogKind
{
    Select,
    Insert,
    Update,
    Delete,
    Ddl,

    /// <summary>Câu SQL khác: BEGIN / COMMIT / SET / SHOW / CALL / DO / COPY / EXPLAIN...</summary>
    OtherSql,

    /// <summary>ERROR / FATAL / PANIC / WARNING.</summary>
    Error,

    /// <summary>Kết nối / ngắt kết nối (log_connections, log_disconnections).</summary>
    Connection,

    /// <summary>Thông báo của server: khởi động, tắt, checkpoint...</summary>
    Server,
}

/// <summary>1 mục nhật ký (1 dòng log + các dòng nối tiếp, DETAIL / STATEMENT / duration đi kèm).</summary>
public sealed class LogEntry
{
    public string Time { get; set; } = string.Empty;
    public int? Pid { get; set; }
    public string User { get; set; } = string.Empty;
    public string Database { get; set; } = string.Empty;
    public string Client { get; set; } = string.Empty;
    public string App { get; set; } = string.Empty;
    public string SqlState { get; set; } = string.Empty;

    /// <summary>LOG / ERROR / FATAL / WARNING...</summary>
    public string Level { get; set; } = string.Empty;

    public LogKind Kind { get; set; } = LogKind.Server;

    /// <summary>Nội dung sau "LEVEL:  " (cả dòng nối tiếp).</summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>Câu SQL ("statement: ...", "execute ...: ...", hoặc STATEMENT đi kèm lỗi); rỗng nếu không có.</summary>
    public string Sql { get; set; } = string.Empty;

    public double? DurationMs { get; set; }

    /// <summary>Các dòng DETAIL / HINT / CONTEXT / QUERY / LOCATION đi kèm (vd tham số $1 của câu do ứng dụng gửi).</summary>
    public string Detail { get; set; } = string.Empty;

    public List<string> RawLines { get; } = [];

    /// <summary>Câu SQL, không có thì thông báo.</summary>
    public string Text => Sql.Length > 0 ? Sql : Message;

    private DateTime? _at;
    private bool _atParsed;

    /// <summary>Giờ của dòng (giờ ghi trong log, bỏ múi giờ) để lọc Từ / Đến; null nếu dòng không có giờ (%t / %m).</summary>
    public DateTime? At
    {
        get
        {
            if (!_atParsed)
            {
                _atParsed = true;
                _at = LogTimeBound.ParseEntryTime(Time);
            }
            return _at;
        }
    }
}

/// <summary>
/// 1 mốc giờ ô Từ / Đến gõ: "14:02", "14:02:30", "11-26 14:02", "2026-11-26 14:02[:30]", "2026-11-26" (/ thay - cũng được).
/// [Start, End) = cả khoảng mốc đó phủ (14:02 → 14:02:00 tới 14:03:00) để "Đến 14:02" gồm cả 14:02:59.
/// Thiếu ngày thì lấy ngày / năm của <c>reference</c> (dòng log mới nhất đã đọc).
/// </summary>
public sealed record LogTimeBound(DateTime Start, DateTime End)
{
    private static readonly string[] DateTimeFormats = ["yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd H:mm:ss", "yyyy-MM-dd HH:mm", "yyyy-MM-dd H:mm"];

    public static bool TryParse(string text, DateTime reference, out LogTimeBound? bound)
    {
        bound = null;
        var t = string.Join(' ', text.Trim().Replace('/', '-').Split(' ', StringSplitOptions.RemoveEmptyEntries));
        if (t.Length == 0)
        {
            return true; // trống = không giới hạn
        }
        var parts = t.Split(' ');
        string date;
        string time;
        if (parts.Length == 1 && t.Contains(':'))
        {
            (date, time) = (reference.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), t);
        }
        else if (parts.Length == 1)
        {
            (date, time) = (t, string.Empty);
        }
        else if (parts.Length == 2)
        {
            (date, time) = (parts[0], parts[1]);
        }
        else
        {
            return false;
        }
        if (date.Count(c => c == '-') == 1)
        {
            date = reference.Year.ToString(CultureInfo.InvariantCulture) + "-" + date; // 11-26 → năm của log
        }
        var dateParts = date.Split('-');
        if (dateParts.Length != 3)
        {
            return false;
        }
        date = $"{dateParts[0]}-{dateParts[1].PadLeft(2, '0')}-{dateParts[2].PadLeft(2, '0')}";
        if (time.Length == 0)
        {
            if (!DateTime.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day))
            {
                return false;
            }
            bound = new LogTimeBound(day, day.AddDays(1));
            return true;
        }
        if (!DateTime.TryParseExact(date + " " + time, DateTimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var at))
        {
            return false;
        }
        bound = new LogTimeBound(at, time.Count(c => c == ':') == 2 ? at.AddSeconds(1) : at.AddMinutes(1));
        return true;
    }

    /// <summary>"2026-11-26 14:02:29 +07" / "2026-11-26 14:02:29.123 +07" → giờ đó (bỏ múi giờ).</summary>
    public static DateTime? ParseEntryTime(string time)
    {
        if (time.Length < 19 || !DateTime.TryParseExact(time.AsSpan(0, 19), "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var at))
        {
            return null;
        }
        if (time.Length > 20 && time[19] == '.')
        {
            var end = 20;
            while (end < time.Length && char.IsAsciiDigit(time[end]))
            {
                end++;
            }
            if (end > 20 && double.TryParse("0." + time[20..end], NumberStyles.Float, CultureInfo.InvariantCulture, out var fraction))
            {
                at = at.AddTicks((long)Math.Round(fraction * TimeSpan.TicksPerSecond));
            }
        }
        return at;
    }
}

/// <summary>Kết quả đọc 1 đoạn log: các mục + số dòng không nhận ra định dạng (khác log_line_prefix / lc_messages).</summary>
public sealed record LogParseResult(List<LogEntry> Entries, int UnknownLines);

/// <summary>
/// Biến <c>log_line_prefix</c> của server (vd "%m [%p] %q%u@%d ") thành regex để tách giờ / pid / user / database / máy /
/// ứng dụng / mã lỗi ở đầu mỗi dòng log. Giá trị tự do (user, app...) khớp ngắn nhất tới phần chữ cố định phía sau.
/// %q: tiến trình nền của server không in phần sau %q → phần đó là tuỳ chọn.
/// </summary>
public sealed class LogLinePrefix
{
    private const string Levels = "LOG|ERROR|FATAL|PANIC|WARNING|NOTICE|INFO|DEBUG[1-5]?|DETAIL|HINT|CONTEXT|STATEMENT|QUERY|LOCATION";
    private const string Stamp = @"\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}";

    private readonly Regex _regex;
    private readonly Dictionary<string, char> _groups = [];

    public string Prefix { get; }

    public LogLinePrefix(string prefix)
    {
        Prefix = prefix;
        var head = new StringBuilder("^");
        var optionalFrom = -1;
        for (var i = 0; i < prefix.Length; i++)
        {
            if (prefix[i] != '%' || i + 1 >= prefix.Length)
            {
                head.Append(Regex.Escape(prefix[i].ToString()));
                continue;
            }
            var j = i + 1;
            while (j < prefix.Length && (prefix[j] == '-' || char.IsDigit(prefix[j])))
            {
                j++; // %-10u: canh lề bằng khoảng trắng
            }
            if (j >= prefix.Length)
            {
                break;
            }
            var padded = j > i + 1;
            var escape = prefix[j];
            i = j;
            if (escape == '%')
            {
                head.Append('%');
                continue;
            }
            if (escape == 'q')
            {
                optionalFrom = head.Length;
                continue;
            }
            var name = "g" + _groups.Count;
            _groups[name] = escape;
            var pattern = escape switch
            {
                'p' => @"\d+",
                'P' or 'l' or 'x' => @"\d*",
                'e' => "[0-9A-Z]{5}",
                'c' => @"[0-9a-f]+\.[0-9a-f]+",
                'n' => @"\d+(?:\.\d+)?",
                'Q' => @"-?\d+",
                't' or 's' => Stamp + @"(?: \S+)?",
                'm' => Stamp + @"\.\d{3}(?: \S+)?",
                _ => ".*?",
            };
            head.Append(padded ? $@"\s*(?<{name}>{pattern})\s*" : $"(?<{name}>{pattern})");
        }
        var text = head.ToString();
        if (optionalFrom >= 0)
        {
            text = text[..optionalFrom] + "(?:" + text[optionalFrom..] + ")?";
        }
        _regex = new Regex(text + $"(?<level>{Levels}):  (?<msg>.*)$", RegexOptions.CultureInvariant | RegexOptions.Compiled);
    }

    /// <summary>Có trong prefix không (vd 'u' = user) - thiếu thì cột đó trống.</summary>
    public bool Has(char escape) => _groups.ContainsValue(escape);

    /// <summary>Tách 1 dòng; không phải dòng đầu của 1 mục (dòng nối tiếp, định dạng khác) → null.</summary>
    public LogEntry? Match(string line)
    {
        var m = _regex.Match(line);
        if (!m.Success)
        {
            return null;
        }
        var e = new LogEntry { Level = m.Groups["level"].Value, Message = m.Groups["msg"].Value };
        foreach (var (name, escape) in _groups)
        {
            var g = m.Groups[name];
            if (!g.Success)
            {
                continue;
            }
            var v = g.Value.Trim();
            switch (escape)
            {
                case 't' or 'm' when e.Time.Length == 0:
                    e.Time = v;
                    break;
                case 'p' when e.Pid is null && int.TryParse(v, NumberStyles.None, CultureInfo.InvariantCulture, out var pid):
                    e.Pid = pid;
                    break;
                case 'u':
                    e.User = v;
                    break;
                case 'd':
                    e.Database = v;
                    break;
                case 'r' or 'h' when e.Client.Length == 0:
                    e.Client = v;
                    break;
                case 'a':
                    e.App = v;
                    break;
                case 'e':
                    e.SqlState = v;
                    break;
            }
        }
        return e;
    }
}

/// <summary>
/// Đọc nội dung file log dạng stderr của PostgreSQL thành các mục: ghép dòng nối tiếp (bắt đầu bằng Tab - câu SQL nhiều dòng),
/// gắn DETAIL / HINT / STATEMENT... vào mục trước cùng pid, gắn dòng "duration: N ms" (log_duration) vào câu trước cùng pid;
/// phân loại SELECT / INSERT / UPDATE / DELETE / DDL / lỗi / kết nối. Mật khẩu trong câu (PASSWORD '...') luôn bị che.
/// </summary>
public static class ServerLogParser
{
    /// <summary>application_name DbTools dùng khi kết nối (Pg.ConnectionString) - mặc định ẩn các câu của chính DbTools.</summary>
    public const string OwnApp = "AppSuite DbTools";

    private static readonly Regex StatementRegex = new(
        @"^(?:duration: (?<dur>[\d.]+) ms\s+)?(?<what>statement|execute [^:]*|parse [^:]*|bind [^:]*): (?<sql>.*)$",
        RegexOptions.Singleline | RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly Regex DurationOnly = new(@"^duration: (?<dur>[\d.]+) ms$", RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly Regex PasswordRegex = new(@"(?i)(\bPASSWORD\s+)'(?:[^']|'')*'", RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly Regex Comments = new(@"^\s*(?:--[^\n]*\n|/\*.*?\*/|\(|\s)*", RegexOptions.Singleline | RegexOptions.CultureInvariant | RegexOptions.Compiled);

    private static readonly Regex DataVerb = new(@"\b(INSERT|UPDATE|DELETE|MERGE)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

    /// <param name="text">Nội dung (hoặc đoạn cuối) file log.</param>
    /// <param name="partialStart">Đoạn đọc bắt đầu giữa file: bỏ dòng đầu (có thể bị cắt) và các dòng nối tiếp mồ côi.</param>
    public static LogParseResult Parse(string text, LogLinePrefix prefix, bool partialStart = false)
    {
        var reader = new ServerLogReader(prefix);
        reader.Append(text, partialStart);
        reader.Flush();
        return new LogParseResult(reader.Entries, reader.UnknownLines);
    }

    internal static bool IsStatementLog(LogEntry e) => e.Level == "LOG" && StatementRegex.Match(e.Message) is { Success: true };

    internal static void ApplyStatement(LogEntry e)
    {
        if (e.Level == "LOG" && StatementRegex.Match(e.Message) is { Success: true } s)
        {
            e.Sql = s.Groups["sql"].Value;
            e.Message = s.Groups["what"].Value;
            if (s.Groups["dur"].Success)
            {
                e.DurationMs = ParseMs(s.Groups["dur"].Value);
            }
        }
    }

    internal static double? DurationOnlyMs(string message) =>
        DurationOnly.Match(message) is { Success: true } d ? ParseMs(d.Groups["dur"].Value) : null;

    /// <summary>Câu gần nhất cùng pid chưa có thời gian chạy (dòng duration đứng ngay sau câu, có thể xen dòng của pid khác).</summary>
    internal static LogEntry? FindStatement(List<LogEntry> entries, int? pid)
    {
        for (var i = entries.Count - 1; i >= Math.Max(0, entries.Count - 200); i--)
        {
            var e = entries[i];
            if (e.Pid == pid)
            {
                return e.Sql.Length > 0 && e.DurationMs is null && e.Level == "LOG" ? e : null;
            }
        }
        return null;
    }

    private static double? ParseMs(string text) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var ms) ? ms : null;

    internal static void Finish(LogEntry e)
    {
        e.Sql = MaskPasswords(e.Sql);
        e.Message = MaskPasswords(e.Message);
        e.Detail = MaskPasswords(e.Detail);
        for (var i = 0; i < e.RawLines.Count; i++)
        {
            e.RawLines[i] = MaskPasswords(e.RawLines[i]);
        }
        e.Kind = e.Level switch
        {
            "ERROR" or "FATAL" or "PANIC" or "WARNING" => LogKind.Error,
            "LOG" when e.Sql.Length > 0 => KindOf(e.Sql),
            _ when e.Message.StartsWith("connection ", StringComparison.Ordinal)
                   || e.Message.StartsWith("disconnection:", StringComparison.Ordinal) => LogKind.Connection,
            _ => e.Kind,
        };
    }

    /// <summary>Che mật khẩu: ALTER ROLE x PASSWORD 'bí mật' → PASSWORD '***'.</summary>
    public static string MaskPasswords(string text) =>
        text.Contains("password", StringComparison.OrdinalIgnoreCase) ? PasswordRegex.Replace(text, "$1'***'") : text;

    /// <summary>Loại câu theo từ khoá đầu (bỏ chú thích, dấu mở ngoặc). WITH ... → theo lệnh chính sau các CTE nếu là lệnh ghi
    /// (WITH x AS (DELETE ...) INSERT ... là INSERT, như Chép tên bảng); lệnh chính là SELECT mà CTE có ghi thì theo lệnh ghi
    /// đầu tiên (câu vẫn xoá / sửa dữ liệu, lọc DELETE không được bỏ sót); không ghi gì thì SELECT. TRUNCATE tính là DELETE (xoá dữ liệu), MERGE là UPDATE.</summary>
    public static LogKind KindOf(string sql)
    {
        var rest = sql[Comments.Match(sql).Length..];
        var end = 0;
        while (end < rest.Length && char.IsLetter(rest[end]))
        {
            end++;
        }
        return rest[..end].ToUpperInvariant() switch
        {
            "SELECT" or "VALUES" or "TABLE" => LogKind.Select,
            "INSERT" => LogKind.Insert,
            "UPDATE" or "MERGE" => LogKind.Update,
            "DELETE" or "TRUNCATE" => LogKind.Delete,
            "CREATE" or "ALTER" or "DROP" or "COMMENT" or "GRANT" or "REVOKE" => LogKind.Ddl,
            "WITH" => (LogTables.MainVerb(rest) is { Length: > 0 } main ? main
                    : DataVerb.Match(LogTables.Blank(rest)) is { Success: true } m ? m.Value.ToUpperInvariant() : string.Empty) switch
            {
                "INSERT" => LogKind.Insert,
                "UPDATE" or "MERGE" => LogKind.Update,
                "DELETE" or "TRUNCATE" => LogKind.Delete,
                _ => LogKind.Select,
            },
            _ => LogKind.OtherSql,
        };
    }

    public static string KindText(LogKind kind) => kind switch
    {
        LogKind.Select => "SELECT",
        LogKind.Insert => "INSERT",
        LogKind.Update => "UPDATE",
        LogKind.Delete => "DELETE",
        LogKind.Ddl => "DDL",
        LogKind.OtherSql => "SQL khác",
        LogKind.Error => "Lỗi",
        LogKind.Connection => "Kết nối",
        _ => "Server",
    };
}


/// <summary>
/// Đọc log nối tiếp (trang Nhật ký server - Theo dõi): <see cref="Append"/> nhận từng đoạn mới của file, đoạn có thể bị cắt
/// giữa dòng (giữ phần dở tới lần sau) hoặc giữa 1 câu nhiều dòng (dòng nối tiếp tới sau vẫn ghép vào mục cuối). Đọc 1 lần
/// = Append + <see cref="Flush"/> (<see cref="ServerLogParser.Parse"/>), cho ra cùng kết quả như đọc nối tiếp nhiều đoạn.
/// </summary>
public sealed class ServerLogReader(LogLinePrefix prefix)
{
    private enum Part { Message, Sql, Detail }

    private LogEntry? _current;
    private Part _part = Part.Message;
    private string _carry = string.Empty;
    private bool _skipOrphans;

    public List<LogEntry> Entries { get; } = [];

    public int UnknownLines { get; private set; }

    /// <summary>Thêm 1 đoạn. Trả vị trí mục đầu tiên có thể đã đổi (mục cuối trước đó nhận thêm dòng nối tiếp) - các mục từ
    /// đó trở đi cần hiện lại.</summary>
    /// <param name="partialStart">Đoạn bắt đầu giữa file (đọc N MB cuối): bỏ dòng đầu bị cắt và dòng nối tiếp mồ côi.</param>
    public int Append(string text, bool partialStart = false)
    {
        var firstTouched = _current is null ? Entries.Count : Math.Max(0, Entries.LastIndexOf(_current));
        var data = _carry + text;
        var end = data.LastIndexOf('\n');
        if (end < 0)
        {
            _carry = data;
            return firstTouched;
        }
        _carry = data[(end + 1)..];
        var lines = data[..end].Split('\n');
        var first = 0;
        if (partialStart && Entries.Count == 0 && _current is null)
        {
            first = 1;
            _skipOrphans = true;
        }
        for (var i = first; i < lines.Length; i++)
        {
            Line(lines[i].TrimEnd('\r'));
        }
        Finish(firstTouched);
        return firstTouched;
    }

    /// <summary>Hết dữ liệu (đọc 1 lần): xử lý nốt dòng cuối không có \n.</summary>
    public void Flush()
    {
        if (_carry.Length == 0)
        {
            return;
        }
        var firstTouched = _current is null ? Entries.Count : Math.Max(0, Entries.LastIndexOf(_current));
        var line = _carry.TrimEnd('\r');
        _carry = string.Empty;
        Line(line);
        Finish(firstTouched);
    }

    private void Line(string line)
    {
        var e = prefix.Match(line);
        if (e is null)
        {
            if (_current is null)
            {
                if (!_skipOrphans && line.Length > 0)
                {
                    UnknownLines++;
                    Entries.Add(_current = new LogEntry { Message = line, Kind = LogKind.Server });
                    _current.RawLines.Add(line);
                    _part = Part.Message;
                }
                return;
            }
            if (!line.StartsWith('\t') && line.Length > 0)
            {
                UnknownLines++;
            }
            _current.RawLines.Add(line);
            var more = "\n" + (line.StartsWith('\t') ? line[1..] : line);
            switch (_part)
            {
                case Part.Sql:
                    _current.Sql += more;
                    break;
                case Part.Detail:
                    _current.Detail += more;
                    break;
                default:
                    _current.Message += more;
                    break;
            }
            return;
        }
        _skipOrphans = false;

        if (_current is not null && e.Pid == _current.Pid && e.Level is "DETAIL" or "HINT" or "CONTEXT" or "STATEMENT" or "QUERY" or "LOCATION")
        {
            _current.RawLines.Add(line);
            if (e.Level == "STATEMENT" && _current.Sql.Length == 0)
            {
                _current.Sql = e.Message;
                _part = Part.Sql;
            }
            else
            {
                _current.Detail += (_current.Detail.Length > 0 ? "\n" : string.Empty) + e.Level + ": " + e.Message;
                _part = Part.Detail;
            }
            return;
        }

        if (ServerLogParser.DurationOnlyMs(e.Message) is { } ms && ServerLogParser.FindStatement(Entries, e.Pid) is { } owner)
        {
            owner.DurationMs = ms;
            owner.RawLines.Add(line);
            _current = owner;
            _part = Part.Detail;
            return;
        }

        _current = e;
        _current.RawLines.Add(line);
        _part = Part.Message;
        if (ServerLogParser.IsStatementLog(e))
        {
            ServerLogParser.ApplyStatement(e);
            _part = Part.Sql;
        }
        Entries.Add(_current);
    }

    /// <summary>Che mật khẩu + phân loại lại các mục từ <paramref name="from"/> (mục cuối có thể vừa nhận thêm dòng).</summary>
    private void Finish(int from)
    {
        for (var i = from; i < Entries.Count; i++)
        {
            ServerLogParser.Finish(Entries[i]);
        }
    }
}
/// <summary>Bộ lọc trang Nhật ký server: loại, chữ trong SQL / thông báo (hỗ trợ !tiền_tố, !*chứa, ^tiền_tố, >100ms, ghép bằng dấu ;),
/// user, database, máy / IP / ứng dụng (đều chứa, không phân biệt hoa thường), ẩn câu của chính DbTools,
/// giờ Từ (gồm cả mốc) / Đến (gồm cả phút / giây của mốc); có lọc giờ thì dòng không có giờ bị ẩn.</summary>
public sealed partial record LogFilter(IReadOnlySet<LogKind> Kinds, string Text = "", string User = "", string Database = "", string Client = "",
    bool HideOwn = true, bool HideSystem = true, LogTimeBound? From = null, LogTimeBound? To = null)
{
    [GeneratedRegex(@"^(?<op>>=|<=|>|<)\s*(?<val>\d+(?:\.\d+)?)\s*ms$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex DurationFilterRegex();

    [GeneratedRegex(@"\b(?:pg_catalog|information_schema|pg_stat_\w+|pg_settings|pg_class|pg_namespace|pg_attribute|pg_type|pg_proc|pg_roles|pg_database|pg_tables|pg_views|pg_indexes|pg_ls_logdir|pg_read_binary_file|pg_current_logfile|current_database)\b",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex SystemObjectRegex();

    public bool Matches(LogEntry e) =>
        Kinds.Contains(e.Kind)
        && !(HideOwn && IsOwnEntry(e))
        && !(HideSystem && IsSystemEntry(e))
        && (From is null || e.At >= From.Start)
        && (To is null || e.At < To.End)
        && Has(e.User, User)
        && Has(e.Database, Database)
        && (Has(e.Client, Client) || Has(e.App, Client))
        && MatchText(e, Text);

    private static bool IsOwnEntry(LogEntry e)
    {
        if (e.App == ServerLogParser.OwnApp)
        {
            return true;
        }
        // Dự phòng khi log_line_prefix không có %a (vd chỉ có %t): nhận diện qua đặc trưng câu đọc log của DbTools
        if (e.App.Length == 0 && e.Sql.Length > 0)
        {
            return e.Sql.Contains("pg_read_binary_file(current_setting('log_directory')", StringComparison.Ordinal)
                || e.Sql.Contains("pg_current_logfile('stderr')", StringComparison.Ordinal)
                || e.Sql.Contains("pg_ls_logdir()", StringComparison.Ordinal)
                || e.Sql.Contains("pg_has_role(current_user, 'pg_monitor'", StringComparison.Ordinal)
                || e.Sql.Contains("FROM pg_settings WHERE name = ANY($1)", StringComparison.Ordinal);
        }
        return false;
    }
    private static bool IsSystemEntry(LogEntry e) =>
       e.Sql.Length > 0 && SystemObjectRegex().IsMatch(e.Sql);

    private static bool MatchText(LogEntry e, string filter)
    {
        if (string.IsNullOrWhiteSpace(filter))
        {
            return true;
        }

        // e.Text = e.Sql nếu có, ngược lại = e.Message -> dùng để xét tiền tố đầu câu (^ và !)
        var head = e.Text.AsSpan().TrimStart();

        foreach (var rawTerm in filter.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            // 1. Lọc thời gian chạy: >100ms, >=500ms, <10ms, <=5.5ms
            if ((rawTerm[0] is '>' or '<') && DurationFilterRegex().Match(rawTerm) is { Success: true } dm
                && double.TryParse(dm.Groups["val"].ValueSpan, NumberStyles.Float, CultureInfo.InvariantCulture, out var targetMs))
            {
                if (e.DurationMs is not { } actualMs)
                {
                    return false; // Dòng không có duration thì ẩn khi đang lọc thời gian
                }
                var pass = dm.Groups["op"].Value switch
                {
                    ">" => actualMs > targetMs,
                    ">=" => actualMs >= targetMs,
                    "<" => actualMs < targetMs,
                    "<=" => actualMs <= targetMs,
                    _ => true,
                };
                if (!pass)
                {
                    return false;
                }
                continue;
            }

            // 2. Phủ định chứa ở bất kỳ đâu: !*từ_khoá
            if (rawTerm.StartsWith("!*", StringComparison.Ordinal))
            {
                var excludedSub = rawTerm.AsSpan(2).Trim();
                if (!excludedSub.IsEmpty && (Contains(e.Sql, excludedSub) || Contains(e.Message, excludedSub) || Contains(e.Detail, excludedSub)))
                {
                    return false;
                }
                continue;
            }

            // 3. Phủ định tiền tố đầu câu: !từ_khoá
            if (rawTerm.StartsWith('!'))
            {
                var excludedPrefix = rawTerm.AsSpan(1).TrimStart();
                if (!excludedPrefix.IsEmpty && head.StartsWith(excludedPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
                continue;
            }

            // 4. Khớp tiền tố đầu câu: ^từ_khoá
            if (rawTerm.StartsWith('^'))
            {
                var requiredPrefix = rawTerm.AsSpan(1).TrimStart();
                if (!requiredPrefix.IsEmpty && !head.StartsWith(requiredPrefix, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
                continue;
            }

            // 5. Tìm kiếm thông thường: chứa từ khoá ở bất kỳ đâu
            if (!Has(e.Sql, rawTerm) && !Has(e.Message, rawTerm) && !Has(e.Detail, rawTerm))
            {
                return false;
            }
        }

        return true;
    }

    private static bool Has(string value, string part) =>
        part.Trim().Length == 0 || value.Contains(part.Trim(), StringComparison.OrdinalIgnoreCase);

    private static bool Contains(string value, ReadOnlySpan<char> part) =>
        value.AsSpan().Contains(part, StringComparison.OrdinalIgnoreCase);
}

/// <summary>Xuất các mục đang lọc: CSV (mở bằng CsvEditor / Excel) hoặc TXT (đúng các dòng log gốc).</summary>
public static class ServerLogExport
{
    public static readonly string[] Header =
        ["Giờ", "PID", "User", "Database", "Máy", "Ứng dụng", "Loại", "Mức", "Mã lỗi", "Thời gian (ms)", "Câu SQL / thông báo", "Chi tiết"];

    public static string ToCsv(IEnumerable<LogEntry> entries)
    {
        var w = new StringWriter();
        MockOutput.WriteCsv(w, Header, entries.Select(e => new string?[]
        {
            e.Time, e.Pid?.ToString(CultureInfo.InvariantCulture) ?? string.Empty, e.User, e.Database, e.Client, e.App,
            ServerLogParser.KindText(e.Kind), e.Level, e.SqlState,
            e.DurationMs?.ToString("0.###", CultureInfo.InvariantCulture) ?? string.Empty, e.Text, e.Detail,
        }), new CsvOptions());
        return w.ToString();
    }

    public static string ToText(IEnumerable<LogEntry> entries) =>
        string.Concat(entries.SelectMany(e => e.RawLines).Select(l => l + "\r\n"));
}

/// <summary>Cấu hình log của server + quyền của user (đọc bằng SQL).</summary>
public sealed record LogServerInfo(IReadOnlyDictionary<string, string> Settings, bool Superuser, bool Monitor, bool ReadFiles)
{
    public string Get(string name) => Settings.TryGetValue(name, out var v) ? v : string.Empty;
}

/// <summary>1 file log: tên, dung lượng, giờ sửa (để tính tổng dung lượng / tốc độ tăng).</summary>
public sealed record LogFileStat(string Name, long Size, DateTime Modified);

/// <summary>1 dòng ở thẻ Cấu hình log (cảnh báo tô màu).</summary>
public sealed record LogConfigLine(string Text, bool Warning);

/// <summary>Giải thích cấu hình log của server bằng lời: ghi những gì, giữ bao lâu, thiếu gì, có đủ quyền đọc không.</summary>
public static class LogConfig
{
    /// <summary>Thông số log đọc từ pg_settings.</summary>
    public static readonly string[] Names =
    [
        "logging_collector", "log_destination", "log_directory", "log_filename", "log_statement", "log_min_duration_statement",
        "log_duration", "log_line_prefix", "log_connections", "log_disconnections", "log_rotation_age", "log_rotation_size",
        "log_truncate_on_rotation", "lc_messages", "data_directory",
    ];

    /// <param name="files">File trong thư mục log (pg_ls_logdir).</param>
    /// <param name="warnBytes">Ngưỡng cảnh báo dung lượng thư mục log (Cài đặt, mặc định 1 GB).</param>
    public static List<LogConfigLine> Describe(LogServerInfo s, IReadOnlyList<LogFileStat> files, long warnBytes, DateTime now)
    {
        var fileCount = files.Count;
        var totalBytes = files.Sum(f => f.Size);
        var lines = new List<LogConfigLine>();
        if (s.Get("logging_collector") != "on")
        {
            lines.Add(new("Không ghi ra file (logging_collector = off): log chỉ ở stderr / Event Log của máy server - DbTools không đọc được qua SQL.", true));
        }
        else
        {
            lines.Add(new($"Ghi file vào {s.Get("log_directory")} (trên máy server), tên {s.Get("log_filename")}.", false));
        }

        var statement = s.Get("log_statement");
        var minDuration = int.TryParse(s.Get("log_min_duration_statement"), out var md) ? md : -1;
        var what = statement switch
        {
            "all" => "mọi câu lệnh (cả SELECT)",
            "mod" => "câu DDL + INSERT / UPDATE / DELETE / TRUNCATE (không có SELECT)",
            "ddl" => "chỉ câu DDL (CREATE / ALTER / DROP...)",
            _ => null,
        };
        var slow = minDuration switch
        {
            0 => "mọi câu kèm thời gian chạy",
            > 0 => $"câu chạy lâu hơn {minDuration:N0} ms",
            _ => null,
        };
        if (what is null && slow is null)
        {
            lines.Add(new("Không ghi câu lệnh (log_statement = none, log_min_duration_statement = -1): chỉ có lỗi, khởi động / tắt server. "
                + "Muốn có lịch sử câu lệnh phải nhờ DBA bật log_statement.", true));
        }
        else
        {
            lines.Add(new("Ghi " + string.Join("; thêm ", new[] { what, slow }.Where(x => x is not null)) + ".", false));
        }

        var prefix = new LogLinePrefix(s.Get("log_line_prefix"));
        var missing = new List<string>();
        if (!prefix.Has('t') && !prefix.Has('m'))
        {
            missing.Add("giờ (%t / %m)");
        }
        if (!prefix.Has('u'))
        {
            missing.Add("user (%u)");
        }
        if (!prefix.Has('d'))
        {
            missing.Add("database (%d)");
        }
        if (!prefix.Has('r') && !prefix.Has('h'))
        {
            missing.Add("máy / IP (%r / %h)");
        }
        if (!prefix.Has('p'))
        {
            missing.Add("pid (%p - ghép thời gian chạy, chi tiết lỗi với câu)");
        }
        lines.Add(missing.Count == 0
            ? new($"Đầu dòng log (log_line_prefix = '{s.Get("log_line_prefix")}') có đủ giờ, user, database, máy, ứng dụng.", false)
            : new($"log_line_prefix = '{s.Get("log_line_prefix")}' thiếu {string.Join(", ", missing)} - cột đó sẽ trống.", true));

        var retention = Retention(s, fileCount, totalBytes, out var unlimited);
        lines.Add(retention);
        if (fileCount > 0)
        {
            lines.Add(Volume(files, warnBytes, unlimited, now));
        }

        if (s.Get("lc_messages") is { Length: > 0 } lc && !lc.StartsWith('C') && !lc.StartsWith("en", StringComparison.OrdinalIgnoreCase)
            && !lc.Equals("POSIX", StringComparison.OrdinalIgnoreCase))
        {
            lines.Add(new($"Thông báo log không phải tiếng Anh (lc_messages = {lc}): DbTools có thể không nhận ra loại dòng.", true));
        }
        if (s.Get("log_destination").Contains("csvlog") || s.Get("log_destination").Contains("jsonlog"))
        {
            lines.Add(new("Server ghi thêm file .csv / .json (csvlog / jsonlog): bản này chỉ đọc file .log.", false));
        }
        if (!s.Superuser && !s.Monitor)
        {
            lines.Add(new("User không phải superuser / pg_monitor: không xem được danh sách file log (pg_ls_logdir).", true));
        }
        if (!s.Superuser && !s.ReadFiles)
        {
            lines.Add(new("User không phải superuser / pg_read_server_files: không đọc được nội dung file log.", true));
        }
        return lines;
    }

    /// <summary>Giữ log bao lâu: tên file theo thứ (%a) / ngày (%d) / giờ (%H) + ghi đè khi xoay vòng → tự giới hạn; còn lại lớn dần.</summary>
    private static LogConfigLine Retention(LogServerInfo s, int fileCount, long totalBytes, out bool unlimited)
    {
        unlimited = false;
        var name = s.Get("log_filename");
        var size = $"hiện {fileCount} file, {Size(totalBytes)}";
        if (s.Get("log_truncate_on_rotation") == "on")
        {
            if (name.Contains("%a"))
            {
                return new($"Chỉ giữ 7 ngày: mỗi thứ trong tuần 1 file, tuần sau ghi đè ({size}). Cần xem lâu hơn thì lưu file về máy (Xuất).", true);
            }
            if (name.Contains("%d"))
            {
                return new($"Giữ khoảng 1 tháng: file theo ngày trong tháng, tháng sau ghi đè ({size}).", false);
            }
            if (name.Contains("%H"))
            {
                return new($"Chỉ giữ 24 giờ: file theo giờ, hôm sau ghi đè ({size}).", true);
            }
        }
        unlimited = true;
        return new($"Không tự xoá file cũ ({size}) - thư mục log lớn dần, cần dọn định kỳ.", false);
    }

    /// <summary>
    /// Dung lượng: tổng, file lớn nhất, tốc độ tăng ước tính (file sửa trong 7 ngày qua / số ngày). Cảnh báo khi tổng vượt
    /// <paramref name="warnBytes"/>, hoặc khi server không tự xoá file cũ mà theo tốc độ này dưới 30 ngày nữa sẽ vượt.
    /// DbTools không biết ổ đĩa của máy server còn trống bao nhiêu (PostgreSQL không có câu SQL cho việc này).
    /// </summary>
    public static LogConfigLine Volume(IReadOnlyList<LogFileStat> files, long warnBytes, bool unlimited, DateTime now)
    {
        var total = files.Sum(f => f.Size);
        var largest = files.MaxBy(f => f.Size)!;
        var recent = files.Where(f => f.Modified > now.AddDays(-7)).ToList();
        // File sửa lần cuối cách đây N ngày đã chứa log của ngày đó → phủ N + 1 ngày (7 file theo thứ = 7 ngày).
        var days = recent.Count == 0 ? 7 : Math.Clamp((now - recent.Min(f => f.Modified)).TotalDays + 1, 1, 7);
        var perDay = recent.Sum(f => f.Size) / days;
        var text = $"Dung lượng thư mục log: {Size(total)} ({files.Count} file, lớn nhất {largest.Name} {Size(largest.Size)}); "
            + $"tăng khoảng {Size((long)perDay)} / ngày (theo 7 ngày qua). Ngưỡng cảnh báo {Size(warnBytes)} (đổi ở Cài đặt).";
        if (total > warnBytes)
        {
            return new($"Vượt ngưỡng cảnh báo! {text} Nhờ DBA dọn file cũ / giảm log_statement, hoặc Xuất phần cần giữ về máy.", true);
        }
        if (unlimited && perDay > 0 && (warnBytes - total) / perDay < 30)
        {
            return new($"{text} Theo tốc độ này khoảng {Math.Max(1, (int)((warnBytes - total) / perDay))} ngày nữa sẽ vượt ngưỡng.", true);
        }
        return new(text, false);
    }

    public static string Size(long bytes) => bytes switch
    {
        >= 1L << 30 => $"{bytes / (double)(1L << 30):0.0} GB",
        >= 1L << 20 => $"{bytes / (double)(1L << 20):0.0} MB",
        >= 1L << 10 => $"{bytes / 1024.0:0} KB",
        _ => $"{bytes} byte",
    };
}

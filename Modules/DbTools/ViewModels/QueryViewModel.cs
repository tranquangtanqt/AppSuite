using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DbTools.Core;
using DbTools.Models;
using DbTools.Services;
using Microsoft.Extensions.Logging;

namespace DbTools.ViewModels;

/// <summary>1 dòng trong danh sách Lịch sử câu.</summary>
public sealed class QueryHistoryRow(QueryRecord record)
{
    public QueryRecord Record { get; } = record;

    /// <summary>Câu gọn 1 dòng.</summary>
    public string Sql => string.Join(' ', Record.Sql.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    public string Info => $"{Record.Time:MM-dd HH:mm} · {(Record.Profile.Length > 0 ? Record.Profile : Record.Target)}"
        + (Record.Write ? " · GHI" : string.Empty)
        + (Record.Success ? (Record.Rows is { } n ? $" · {n:N0} dòng" : string.Empty) : " · lỗi")
        + $" · {Record.DurationMs:N0} ms";

    public bool Success => Record.Success;
}

/// <summary>1 dòng của cây Kế hoạch (1 nút EXPLAIN): thụt theo cấp, ▸ / ▾ khi có nút con.</summary>
public sealed class PlanRow(PlanNode node, bool collapsed)
{
    public PlanNode Node { get; } = node;

    public Microsoft.UI.Xaml.Thickness Indent => new(Node.Depth * 18, 0, 0, 0);

    public string Glyph => Node.Children.Count == 0 ? string.Empty : collapsed ? "▸" : "▾";

    public bool HasChildren => Node.Children.Count > 0;

    public string Title => Node.Title;

    public PlanFlag Flag => Node.Flag;

    public string Estimate => $"{Node.PlanRows:N0} dòng · chi phí {Node.TotalCost:N0}";

    public string Actual => Node.TotalActualRows is { } rows
        ? $"{rows:N0} dòng{(Node.Loops > 1 ? $" · {Node.Loops:N0} lần" : string.Empty)}"
        : string.Empty;

    public string Time => Node.SelfMs is { } ms ? $"{ms:N1} ms" : string.Empty;

    public string Percent => Node.Percent is { } p ? $"{p:0}%" : string.Empty;

    /// <summary>Thanh ngang theo % thời gian (tối đa 60 DIP).</summary>
    public double BarWidth => Math.Round((Node.Percent ?? 0) * 0.6, 1);

    /// <summary>Tên cho UIA / chú thích: tiêu đề + số liệu + lý do tô màu.</summary>
    public string Description => string.Join(" · ", new[] { Title, Estimate, Actual, Time, Percent }.Where(s => s.Length > 0))
        + (Node.Reasons.Count > 0 ? " · " + string.Join("; ", Node.Reasons) : string.Empty);
}

/// <summary>
/// Trang "Chạy SQL": ô soạn câu → Chạy (đoạn đang chọn, không chọn thì cả ô) trong 1 giao dịch chỉ đọc (mặc định) hoặc cho
/// phép ghi (hỏi lại, Production phải gõ tên DB) → bảng kết quả của câu trả về dòng cuối, thẻ Thông báo từng câu. Copy / Xuất
/// CSV (mở CsvEditor), lịch sử 200 câu, nhớ ô soạn.
/// </summary>
public sealed partial class QueryViewModel : ObservableObject
{
    private readonly ILogger _log = AppLog.For("Query");
    private readonly QueryHistoryStore _history = new();
    private List<QueryRecord> _records;
    private CancellationTokenSource? _cts;

    /// <summary>Các mức giới hạn dòng trong ô chọn (0 = tất cả).</summary>
    public static readonly int[] RowLimits = [100, 1000, 10000, 0];

    public ObservableCollection<ConnectionProfile> Profiles => AppState.Profiles;

    public ObservableCollection<QueryHistoryRow> History { get; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WriteWarning))]
    private ConnectionProfile? _profile;

    [ObservableProperty]
    private string _sqlText = AppState.Settings.QueryDraft;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(WriteWarning))]
    private bool _allowWrite;

    [ObservableProperty]
    private int _limitIndex = Math.Max(0, Array.IndexOf(RowLimits, AppState.Settings.QueryMaxRows));

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsIdle))]
    [NotifyCanExecuteChangedFor(nameof(CancelCommand), nameof(ExportCsvCommand))]
    private bool _isBusy;

    [ObservableProperty]
    private string _status = "Gõ câu SQL rồi bấm Chạy (Ctrl+Enter / F5). Chọn 1 đoạn thì chỉ chạy đoạn đó.";

    [ObservableProperty]
    private bool _statusIsError;

    /// <summary>Thẻ Thông báo: từng câu đã chạy + NOTICE của server + lệnh bị bỏ qua.</summary>
    [ObservableProperty]
    private string _messages = string.Empty;

    /// <summary>0 = Kết quả, 1 = Thông báo.</summary>
    [ObservableProperty]
    private int _tab;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ExportCsvCommand))]
    [NotifyPropertyChangedFor(nameof(HasTable))]
    private QueryTable? _table;

    [ObservableProperty]
    private string _historyFilter = string.Empty;

    public bool IsIdle => !IsBusy;

    public bool HasTable => Table is not null;

    /// <summary>Dòng đỏ cạnh công tắc khi đang cho phép ghi.</summary>
    public string WriteWarning => !AllowWrite ? string.Empty
        : Profile?.IsProduction == true ? "🔴 Ghi lên PRODUCTION - COMMIT khi mọi câu chạy được"
        : "Câu ghi sẽ được COMMIT khi mọi câu chạy được";

    /// <summary>Trang gắn vào: hỏi lại trước khi chạy ở chế độ cho phép ghi.</summary>
    public Func<RunConfirmation, Task<bool>>? Confirm { get; set; }

    public QueryViewModel()
    {
        Profile = AppState.LastProfile;
        _records = _history.Load();
        RefreshHistory();
    }

    public void EnsureProfile()
    {
        if (Profile is null || !Profiles.Contains(Profile))
        {
            Profile = AppState.LastProfile;
        }
    }

    /// <summary>Đổi server thì luôn về chỉ đọc - không mang chế độ ghi sang server khác.</summary>
    partial void OnProfileChanged(ConnectionProfile? value) => AllowWrite = false;

    partial void OnLimitIndexChanged(int value)
    {
        if (value >= 0 && value < RowLimits.Length)
        {
            AppState.Settings.QueryMaxRows = RowLimits[value];
            AppState.SaveSettings();
        }
    }

    partial void OnHistoryFilterChanged(string value) => RefreshHistory();

    private void RefreshHistory()
    {
        History.Clear();
        foreach (var r in QueryHistoryStore.Filter(_records, HistoryFilter))
        {
            History.Add(new QueryHistoryRow(r));
        }
    }

    public void SaveDraft()
    {
        if (AppState.Settings.QueryDraft != SqlText)
        {
            AppState.Settings.QueryDraft = SqlText;
            AppState.SaveSettings();
        }
    }

    /// <summary>Chạy: <paramref name="selected"/> = đoạn đang chọn trong ô soạn (trống = cả ô).</summary>
    public async Task RunAsync(string? selected, int selectionStart)
    {
        if (IsBusy)
        {
            return;
        }
        if (Profile is not { } profile)
        {
            SetStatus("Chưa có kết nối - thêm ở trang Kết nối.", true);
            return;
        }
        var (text, lineOffset) = QuickQuery.Pick(SqlText, selected, selectionStart);
        var plan = QuickQuery.Plan(text, lineOffset);
        if (plan.Rejected.Count > 0)
        {
            Messages = string.Join(Environment.NewLine, plan.Rejected);
            Tab = 1;
            SetStatus(plan.Rejected[0], true);
            return;
        }
        if (plan.Statements.Count == 0)
        {
            SetStatus("Chưa có câu nào để chạy.", true);
            return;
        }
        var write = AllowWrite;
        if (write && Confirm is not null && !await Confirm(WriteConfirmation(profile, plan)))
        {
            return;
        }

        SaveDraft();
        IsBusy = true;
        _cts = new CancellationTokenSource();
        var notices = new ConcurrentQueue<string>();
        var maxRows = RowLimits[Math.Clamp(LimitIndex, 0, RowLimits.Length - 1)];
        var started = DateTime.Now;
        SetStatus($"Đang chạy {plan.Statements.Count} câu trên {profile.Target}{(write ? " (cho phép ghi)" : " (chỉ đọc)")}...", false);
        QueryOutcome? outcome = null;
        string? openError = null;
        try
        {
            outcome = await Task.Run(() => PgQuery.RunAsync(profile, plan.Statements, write, maxRows, AppState.Settings.QueryTimeoutSeconds,
                _cts.Token, notices.Enqueue));
        }
        catch (OperationCanceledException)
        {
            openError = "Đã huỷ (chưa kết nối xong).";
        }
        catch (Exception ex)
        {
            openError = "Không kết nối được: " + Pg.Describe(ex);
        }
        finally
        {
            IsBusy = false;
            _cts.Dispose();
            _cts = null;
        }

        var lines = new List<string>(plan.Skipped);
        if (outcome is not null)
        {
            lines.AddRange(outcome.Statements.Select(s => s.Describe()));
        }
        lines.AddRange(notices);
        if (openError is not null)
        {
            lines.Add(openError);
        }
        Messages = string.Join(Environment.NewLine, lines);

        if (outcome is null)
        {
            SetStatus(openError!, true);
            AddHistory(profile, text, write, started, false, null, 0, openError!);
            return;
        }
        Table = outcome.Table;
        var tableText = outcome.Table is { } t
            ? $" · bảng {t.Rows.Count:N0} dòng{(t.Truncated ? $" (còn nữa - giới hạn {maxRows:N0}; Xuất CSV lấy đủ)" : string.Empty)}"
            : string.Empty;
        if (outcome.Success)
        {
            Tab = outcome.Table is null ? 1 : 0;
            SetStatus($"Xong {outcome.Statements.Count} câu{tableText} · {outcome.DurationMs:N0} ms · "
                + (write ? "đã COMMIT" : "chỉ đọc (đã ROLLBACK, DB không đổi)"), false);
        }
        else
        {
            Tab = 1;
            SetStatus((outcome.Error == "Đã huỷ" ? $"Đã huỷ (đang chạy câu ở dòng {outcome.ErrorLine})" : $"Lỗi ở dòng {outcome.ErrorLine}: {outcome.Error}")
                + " - đã ROLLBACK, DB không đổi."
                + (!write && ReadOnlyViolation(outcome.Error) ? " Câu này ghi dữ liệu: bật \"Cho phép ghi\" nếu đúng là muốn ghi." : string.Empty), true);
        }
        _log.LogInformation("Chạy SQL {Count} câu trên {Target} ({Mode}): {Result}", plan.Statements.Count, profile.Target,
            write ? "ghi" : "chỉ đọc", outcome.Success ? "xong" : outcome.Error);
        AddHistory(profile, text, write, started, outcome.Success, outcome.Table?.Rows.Count, outcome.DurationMs, outcome.Error ?? string.Empty);
    }

    /// <summary>25006 = read_only_sql_transaction.</summary>
    private static bool ReadOnlyViolation(string? error) => error?.StartsWith("25006", StringComparison.Ordinal) == true;

    private static RunConfirmation WriteConfirmation(ConnectionProfile profile, QueryPlan plan)
    {
        var lines = new List<string>
        {
            $"Server: {profile.Target} (user {profile.Username}) · {profile.SchemaText}",
            $"{plan.Statements.Count} câu, chạy trong 1 giao dịch: mọi câu chạy được thì COMMIT; câu nào lỗi hoặc bấm Huỷ thì ROLLBACK hết.",
        };
        lines.AddRange(plan.Statements.Take(8).Select(s => $"  Dòng {s.Line}: {Shorten(s.Text)}"));
        if (plan.Statements.Count > 8)
        {
            lines.Add($"  ... và {plan.Statements.Count - 8} câu khác");
        }
        return new RunConfirmation("Chạy và COMMIT?", lines, "Chạy và COMMIT",
            ProductionGuard.ForQuery(profile.IsProduction, true, profile.Database, profile.Name));
    }

    private static string Shorten(string sql)
    {
        var one = string.Join(' ', sql.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return one.Length > 120 ? one[..120] + "…" : one;
    }

    private void SetStatus(string text, bool error)
    {
        Status = text;
        StatusIsError = error;
    }

    private void AddHistory(ConnectionProfile profile, string sql, bool write, DateTime time, bool success, long? rows, long ms, string error)
    {
        try
        {
            _records = _history.Add(new QueryRecord
            {
                Time = time, Sql = sql.Trim(), Profile = profile.FullName, Target = profile.Target, Write = write,
                Success = success, Rows = rows, DurationMs = ms, Error = error,
            });
            RefreshHistory();
        }
        catch (Exception ex)
        {
            _log.LogWarning(ex, "Không ghi được lịch sử câu");
        }
    }

    public void LoadFromHistory(QueryHistoryRow row) => SqlText = row.Record.Sql;

    // ----- Kế hoạch (EXPLAIN dạng cây) -----

    private PlanResult? _plan;
    private readonly HashSet<int> _collapsed = [];

    public ObservableCollection<PlanRow> PlanRows { get; } = [];

    /// <summary>Tích = EXPLAIN (ANALYZE, BUFFERS): chạy thật câu để đo (vẫn chỉ đọc + ROLLBACK).</summary>
    [ObservableProperty]
    private bool _explainAnalyze;

    [ObservableProperty]
    private string _planSummary = "Bấm Kế hoạch (Ctrl+E): EXPLAIN câu đang có con trỏ (hoặc đoạn bôi đen, 1 câu). Tích ANALYZE để chạy thật và đo thời gian.";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PlanDetail))]
    private PlanRow? _selectedPlanRow;

    public bool HasPlan => _plan is not null;

    /// <summary>Ô dưới cây: số liệu + lý do tô màu + mọi thuộc tính của nút đang chọn.</summary>
    public string PlanDetail
    {
        get
        {
            if (SelectedPlanRow?.Node is not { } n)
            {
                return _plan is null ? string.Empty : "Chọn 1 nút để xem chi tiết (điều kiện lọc, index, buffers, sort / hash...).";
            }
            var lines = new List<string> { n.Title, ExplainPlan.Numbers(n) };
            if (n.SelfMs is { } self)
            {
                lines.Add($"Thời gian riêng nút này (trừ nút con): {self:N3} ms ({n.Percent:0.#}% cả câu)");
            }
            lines.AddRange(n.Reasons.Select(r => (n.Flag == PlanFlag.Hot ? "🔴 " : "🟠 ") + r));
            lines.AddRange(n.Details.Select(d => $"{d.Key}: {d.Value}"));
            return string.Join(Environment.NewLine, lines);
        }
    }

    /// <summary>Kế hoạch: <paramref name="selected"/> = đoạn bôi đen (trống = câu chứa <paramref name="caret"/>).</summary>
    public async Task ExplainAsync(string? selected, int selectionStart, int caret)
    {
        if (IsBusy)
        {
            return;
        }
        if (Profile is not { } profile)
        {
            SetStatus("Chưa có kết nối - thêm ở trang Kết nối.", true);
            return;
        }
        var (sql, line, error) = ExplainPlan.Pick(SqlText, selected, selectionStart, caret);
        if (sql is null)
        {
            SetStatus(error!, true);
            return;
        }
        var analyze = ExplainAnalyze;
        SaveDraft();
        IsBusy = true;
        _cts = new CancellationTokenSource();
        SetStatus($"Đang {(analyze ? "chạy thật (ANALYZE, chỉ đọc)" : "lấy kế hoạch")} câu ở dòng {line}...", false);
        try
        {
            var plan = await Task.Run(() => PgQuery.ExplainAsync(profile, sql, analyze, AppState.Settings.QueryTimeoutSeconds, _cts.Token));
            _plan = plan;
            _collapsed.Clear();
            RefreshPlanRows();
            SelectedPlanRow = PlanRows.FirstOrDefault(r => r.Node == plan.Slowest) ?? PlanRows.FirstOrDefault(r => r.Flag == PlanFlag.Hot)
                ?? PlanRows.FirstOrDefault();
            PlanSummary = ExplainPlan.Summary(plan);
            Tab = 2;
            SetStatus($"Kế hoạch câu ở dòng {line}: {PlanSummary}" + (analyze ? " - đã ROLLBACK, DB không đổi." : "."), false);
            _log.LogInformation("Kế hoạch {Mode} trên {Target}: {Summary}", analyze ? "ANALYZE" : "ước lượng", profile.Target, PlanSummary);
        }
        catch (OperationCanceledException)
        {
            SetStatus("Đã huỷ.", true);
        }
        catch (Exception ex)
        {
            var message = Pg.Describe(ex);
            Messages = $"Dòng {line}: {message}";
            SetStatus($"Không lấy được kế hoạch (dòng {line}): {message}"
                + (analyze && ReadOnlyViolation(message) ? " ANALYZE chạy thật câu nên câu ghi bị chặn (luôn chỉ đọc) - bỏ tích ANALYZE để xem ước lượng." : string.Empty), true);
        }
        finally
        {
            IsBusy = false;
            _cts?.Dispose();
            _cts = null;
            OnPropertyChanged(nameof(HasPlan));
        }
    }

    private void RefreshPlanRows()
    {
        var selected = SelectedPlanRow?.Node;
        PlanRows.Clear();
        if (_plan is null)
        {
            return;
        }
        void Add(PlanNode n)
        {
            var collapsed = _collapsed.Contains(n.Id);
            PlanRows.Add(new PlanRow(n, collapsed));
            if (!collapsed)
            {
                n.Children.ForEach(Add);
            }
        }
        Add(_plan.Root);
        SelectedPlanRow = PlanRows.FirstOrDefault(r => r.Node == selected);
    }

    /// <summary>Gập / mở nút con.</summary>
    public void TogglePlanNode(PlanRow row)
    {
        if (!row.HasChildren)
        {
            return;
        }
        if (!_collapsed.Add(row.Node.Id))
        {
            _collapsed.Remove(row.Node.Id);
        }
        RefreshPlanRows();
        SelectedPlanRow = PlanRows.FirstOrDefault(r => r.Node == row.Node);
    }

    /// <summary>Kế hoạch dạng chữ (giống psql) để chép.</summary>
    public string? PlanText() => _plan is null ? null : ExplainPlan.ToText(_plan);

    public void PlanCopied() => SetStatus("Đã chép kế hoạch dạng chữ (giống EXPLAIN của psql).", false);

    // ----- Gợi ý tên (danh mục bảng / cột / khoá ngoại, đọc 1 lần cho mỗi hồ sơ + schema) -----

    private SqlCatalog? _catalog;
    private string _catalogKey = string.Empty;
    private Task<SqlCatalog?>? _catalogLoad;

    private static string CatalogKey(ConnectionProfile p) => $"{p.Id}|{p.Target}|{p.SchemaText}";

    /// <summary>Danh mục đã đọc của hồ sơ đang chọn (null = chưa đọc / đã đổi hồ sơ) - lọc lại khi gõ không cần chờ.</summary>
    public SqlCatalog? CachedCatalog => Profile is { } p && _catalogKey == CatalogKey(p) ? _catalog : null;

    /// <summary>Ctrl+Space mà không có gì để gợi ý.</summary>
    public void NoSuggestion(bool inTextOrComment) =>
        SetStatus(inTextOrComment ? "Con trỏ đang ở trong chuỗi / chú thích - không gợi ý." : "Không có tên nào khớp để gợi ý.", false);

    /// <summary>Danh mục cho gợi ý; chưa có thì đọc (search_path theo schema của hồ sơ). <paramref name="reload"/>: đọc lại.</summary>
    public async Task<SqlCatalog?> CatalogAsync(bool reload = false)
    {
        if (Profile is not { } profile)
        {
            SetStatus("Chưa có kết nối - thêm ở trang Kết nối.", true);
            return null;
        }
        var key = CatalogKey(profile);
        if (!reload && _catalog is not null && _catalogKey == key)
        {
            return _catalog;
        }
        if (_catalogLoad is { IsCompleted: false } && _catalogKey == key)
        {
            return await _catalogLoad;
        }
        _catalogKey = key;
        _catalog = null;
        _catalogLoad = LoadCatalogAsync(profile);
        var catalog = await _catalogLoad;
        if (_catalogKey == key)
        {
            _catalog = catalog;
        }
        return catalog;
    }

    private async Task<SqlCatalog?> LoadCatalogAsync(ConnectionProfile profile)
    {
        SetStatus($"Đang đọc tên bảng / cột / khoá ngoại của {profile.Target} để gợi ý...", false);
        try
        {
            using var cts = new CancellationTokenSource(Pg.Within(2 * 60));
            var catalog = await Task.Run(async () =>
            {
                await using var c = await Pg.OpenAsync(profile, cts.Token);
                return await PgInfo.CatalogAsync(c, cts.Token);
            });
            SetStatus($"Gợi ý tên: {catalog.Tables.Count:N0} bảng / view, {catalog.ForeignKeys.Count:N0} khoá ngoại của {profile.Target}. "
                + "Ctrl+Space để gợi ý, gõ dấu chấm sau bí danh để chọn cột.", false);
            return catalog;
        }
        catch (Exception ex)
        {
            SetStatus("Không đọc được tên bảng để gợi ý: " + Pg.Describe(ex), true);
            return null;
        }
    }

    /// <summary>Câu dựng ở Thông tin DB → Dựng SELECT, chờ trang Chạy SQL nhận (hồ sơ, database của trang Thông tin DB, câu).</summary>
    public static (ConnectionProfile Profile, string Database, string Sql)? Pending { get; set; }

    /// <summary>Nhận câu chờ: chọn hồ sơ đó, chèn câu xuống cuối ô soạn (cách 1 dòng trống). Trả vị trí + độ dài để trang bôi đen.</summary>
    public (int Start, int Length)? TakePending()
    {
        if (Pending is not { } p)
        {
            return null;
        }
        Pending = null;
        if (Profiles.Contains(p.Profile))
        {
            Profile = p.Profile;
        }
        var before = SqlText.TrimEnd();
        var prefix = before.Length == 0 ? string.Empty : before + "\r\r";
        SqlText = prefix + p.Sql;
        SetStatus(!string.Equals(p.Database, p.Profile.Database.Trim(), StringComparison.Ordinal)
            ? $"Đã thêm câu dựng từ database {p.Database} - lưu ý: trang này chạy trên database của hồ sơ ({p.Profile.Database})."
            : "Đã thêm câu SELECT vào cuối ô soạn (đang bôi đen) - bấm Chạy để chạy riêng câu này.", false);
        return (prefix.Length, p.Sql.Length);
    }

    [RelayCommand]
    private void ClearHistory()
    {
        _history.Clear();
        _records = [];
        RefreshHistory();
    }

    [RelayCommand(CanExecute = nameof(IsBusy))]
    private void Cancel() => _cts?.Cancel();

    private bool CanExport => !IsBusy && Table is not null;

    /// <summary>Ghi đủ mọi dòng ra &lt;thư mục dump&gt;\ChaySql\&lt;hồ sơ&gt;_&lt;lúc&gt;.csv rồi mở (CsvEditor nếu có).</summary>
    [RelayCommand(CanExecute = nameof(CanExport))]
    private async Task ExportCsvAsync()
    {
        if (Table is not { } table || Profile is not { } profile)
        {
            return;
        }
        var path = Path.Combine(AppState.Settings.DumpFolder, "ChaySql", QuickQuery.ExportFileName(profile.Name, DateTime.Now));
        IsBusy = true;
        _cts = new CancellationTokenSource();
        SetStatus(table.Truncated ? "Đang đọc lại đủ mọi dòng (giao dịch chỉ đọc) và ghi CSV..." : "Đang ghi CSV...", false);
        try
        {
            var count = await Task.Run(() => PgQuery.ExportCsvAsync(profile, table, path, AppState.Settings.QueryTimeoutSeconds, _cts.Token));
            SetStatus($"Đã xuất {count:N0} dòng → {path}", false);
            Shell.OpenData(path);
        }
        catch (OperationCanceledException)
        {
            SetStatus("Đã huỷ xuất CSV.", true);
        }
        catch (Exception ex)
        {
            SetStatus("Không xuất được CSV: " + Pg.Describe(ex)
                + (ReadOnlyViolation(Pg.Describe(ex)) ? " (câu ghi dữ liệu không chạy lại được - giảm phạm vi hoặc chọn giới hạn Tất cả rồi Chạy lại)" : string.Empty), true);
        }
        finally
        {
            IsBusy = false;
            _cts.Dispose();
            _cts = null;
        }
    }

    /// <summary>Báo ở dòng trạng thái sau khi chép (trang làm việc với clipboard).</summary>
    public void Copied(int rows) => SetStatus($"Đã chép {rows:N0} dòng (dán vào Excel / CsvEditor được).", false);
}

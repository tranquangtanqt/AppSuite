using DbTools.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using DbTools.Core;

namespace DbTools.Views;

public sealed partial class ServerLogPage : Page
{
    public ServerLogViewModel ViewModel { get; } = new();

    /// <summary>Trước khi Theo dõi thêm dòng: người dùng đang ở cuối bảng không (đang cuộn lên xem dòng cũ thì không kéo xuống).</summary>
    private bool _atBottom = true;

    public ServerLogPage()
    {
        InitializeComponent();
        foreach (var label in ServerLogViewModel.ReadSizeLabels)
        {
            SizeBox.Items.Add(label);
        }
        SizeBox.SelectedIndex = ViewModel.ReadSizeIndex;
        // "Cuối" = phía dòng mới nhất: cuối bảng khi xếp cũ trước, đầu bảng khi xếp mới trước.
        ViewModel.RowsAppending += (_, _) => _atBottom = ListScroll() is not { } sv
            || (ViewModel.NewestFirst ? sv.VerticalOffset <= 40 : sv.VerticalOffset >= sv.ScrollableHeight - 40);
        ViewModel.RowsAppended += (_, _) =>
        {
            if (_atBottom)
            {
                ScrollToNewest();
            }
        };
        ViewModel.ScrollToEndRequested += (_, _) =>
        {
            _atBottom = true;
            ScrollToNewest();
        };
    }

    protected override void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        ViewModel.EnsureProfile();
    }

    /// <summary>Rời trang thì thôi theo dõi (không giữ kết nối tới server khi không xem).</summary>
    protected override void OnNavigatedFrom(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
    {
        base.OnNavigatedFrom(e);
        ViewModel.StopFollow();
    }

    /// <summary>Lối tắt: mở trang Cấu hình server ở nhóm Log, cùng hồ sơ đang xem.</summary>
    private void EditConfig_Click(object sender, RoutedEventArgs e)
    {
        ConfigFlyout.Hide();
        if (ViewModel.Profile is { } profile)
        {
            ServerConfigViewModel.Request = (profile, "Reporting and Logging");
        }
        App.MainWindow?.ShowPage("ServerConfigPage");
    }

    private void ScrollToNewest()
    {
        if (ViewModel.Rows.Count > 0)
        {
            LogList.ScrollIntoView(ViewModel.NewestFirst ? ViewModel.Rows[0] : ViewModel.Rows[^1]);
        }
    }

    private ScrollViewer? ListScroll() => FindChild<ScrollViewer>(LogList);

    private static T? FindChild<T>(DependencyObject parent) where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T found)
            {
                return found;
            }
            if (FindChild<T>(child) is { } deeper)
            {
                return deeper;
            }
        }
        return null;
    }

    private void RowMenu_Opening(object sender, object e)
    {
        if (sender is not MenuFlyout { Target.DataContext: LogRow row } menu) return;

        // Chọn luôn dòng đang chuột phải để ô Chi tiết bên dưới đồng bộ theo
        ViewModel.Selected = row;

        // Thứ tự Items trong MenuFlyout:
        // [0] Ẩn câu bắt đầu...
        // [1] Separator
        // [2] Chỉ xem User
        // [3] Chỉ xem Database
        // [4] Chỉ xem Máy / Ứng dụng
        // [5] Separator (nhóm giờ)
        // [6] Từ giờ này
        // [7] Đến giờ này
        // [8] Separator
        // [9] Chép câu SQL

        // 1. Mục ẩn tiền tố
        var prefix = ViewModel.ExtractExcludePrefix(row.Entry);
        if (menu.Items[0] is MenuFlyoutItem excludeItem)
        {
            excludeItem.IsEnabled = prefix.Length > 0;
            excludeItem.Text = prefix.Length > 0
                ? $"Ẩn câu bắt đầu bằng \"{prefix}\""
                : "Ẩn câu bắt đầu giống dòng này";
        }

        // 2. Mục lọc User / Database / Client
        SetupFilterItem(menu.Items[2] as MenuFlyoutItem, "Chỉ xem User", row.Entry.User);
        SetupFilterItem(menu.Items[3] as MenuFlyoutItem, "Chỉ xem Database", row.Entry.Database);

        var client = row.Entry.Client.Length > 0 ? row.Entry.Client : row.Entry.App;
        SetupFilterItem(menu.Items[4] as MenuFlyoutItem, "Chỉ xem Máy / Ứng dụng", client);

        // 3. Mục lọc Từ giờ / Đến giờ (dùng định dạng chuẩn "yyyy-MM-dd HH:mm:ss" mà LogTimeBound.TryParse hỗ trợ)
        var stamp = FormatFilterTime(row.Entry);
        var hasTime = stamp.Length > 0;
        menu.Items[5].Visibility = hasTime ? Visibility.Visible : Visibility.Collapsed;

        if (menu.Items[6] is MenuFlyoutItem fromItem)
        {
            fromItem.Visibility = hasTime ? Visibility.Visible : Visibility.Collapsed;
            if (hasTime) fromItem.Text = $"Từ giờ này ({row.Time})";
        }

        if (menu.Items[7] is MenuFlyoutItem toItem)
        {
            toItem.Visibility = hasTime ? Visibility.Visible : Visibility.Collapsed;
            if (hasTime) toItem.Text = $"Đến giờ này ({row.Time})";
        }
    }

    private static void SetupFilterItem(MenuFlyoutItem? item, string label, string value)
    {
        if (item is null) return;
        var hasValue = !string.IsNullOrWhiteSpace(value) && value != "[unknown]";
        item.Visibility = hasValue ? Visibility.Visible : Visibility.Collapsed;
        if (hasValue)
        {
            item.Text = $"{label}: {value}";
        }
    }

    /// <summary>Lấy mốc "yyyy-MM-dd HH:mm:ss" từ Entry.Time (bỏ mili-giây và múi giờ để khớp LogTimeBound.TryParse).</summary>
    private static string FormatFilterTime(LogEntry entry)
    {
        if (entry.At is { } at)
        {
            return at.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
        }
        return entry.Time.Length >= 19 ? entry.Time[..19] : string.Empty;
    }

    private void FilterFromTime_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is LogRow row)
        {
            var stamp = FormatFilterTime(row.Entry);
            if (stamp.Length > 0) ViewModel.FromText = stamp;
        }
    }

    private void FilterToTime_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is LogRow row)
        {
            var stamp = FormatFilterTime(row.Entry);
            if (stamp.Length > 0) ViewModel.ToText = stamp;
        }
    }

    private void ExcludePrefix_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is LogRow row)
            ViewModel.ExcludeRowPrefix(row.Entry);
    }

    private void FilterUser_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is LogRow row)
            ViewModel.UserText = row.Entry.User;
    }

    private void FilterDb_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is LogRow row)
            ViewModel.DatabaseText = row.Entry.Database;
    }

    private void FilterClient_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is LogRow row)
            ViewModel.ClientText = row.Entry.Client.Length > 0 ? row.Entry.Client : row.Entry.App;
    }
}

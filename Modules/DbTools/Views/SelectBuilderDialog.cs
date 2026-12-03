using DbTools.Core;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace DbTools.Views;

public enum SelectBuilderAction
{
    Cancel,
    Open,
    Copy,
}

/// <summary>
/// Hộp thoại Dựng SELECT (trang Thông tin DB → chi tiết bảng): bảng gốc + danh sách bảng nối được theo khoá ngoại (2 chiều, cả
/// khác schema). Tick 1 bảng → thêm JOIN và các bảng nối với nó hiện thêm (đi nhiều bước); bỏ tick → bỏ cả các bước nối tiếp từ
/// nó. Câu SQL xem trước cập nhật ngay.
/// </summary>
internal static class SelectBuilderDialog
{
    public static async Task<(SelectBuilderAction Action, string Sql)> ShowAsync(XamlRoot root, SqlCatalog catalog, CatTable table)
    {
        var planner = new JoinPlanner(catalog, table);
        var list = new StackPanel { Spacing = 2 };
        var commentNames = new CheckBox { Content = "Dùng chú thích cột làm tên cột (AS \"chú thích\")" };
        AutomationProperties.SetAutomationId(commentNames, "SelectCommentNames");
        var preview = new TextBox
        {
            IsReadOnly = true,
            AcceptsReturn = true,
            TextWrapping = TextWrapping.NoWrap,
            FontFamily = new FontFamily("Consolas"),
            FontSize = 12,
            Height = 150,
        };
        ScrollViewer.SetHorizontalScrollBarVisibility(preview, ScrollBarVisibility.Auto);
        ScrollViewer.SetVerticalScrollBarVisibility(preview, ScrollBarVisibility.Auto);
        AutomationProperties.SetAutomationId(preview, "SelectPreview");
        AutomationProperties.SetName(preview, "Câu SELECT");

        void Refresh()
        {
            list.Children.Clear();
            if (planner.Steps.Count > 0)
            {
                list.Children.Add(Header("Đã chọn (bỏ tick = bỏ cả các bảng nối tiếp từ nó)"));
                foreach (var step in planner.Steps)
                {
                    var text = $"{(step.Left ? "LEFT JOIN" : "JOIN")} {catalog.NameFor(step.Link.Table)} {step.Alias}  ·  từ {planner.AliasOf(step.Link.Parent)}: "
                        + planner.Describe(step.Link) + Comment(step.Link.Table.Comment);
                    list.Children.Add(Check(text, true, () => planner.Remove(step)));
                }
            }
            var candidates = planner.Candidates();
            list.Children.Add(Header(candidates.Count == 0
                ? (planner.Steps.Count == 0 ? "Bảng này không có khoá ngoại nối với bảng khác." : "Không còn bảng nào nối thêm được.")
                : "Có thể nối thêm (tick để thêm JOIN)"));
            foreach (var c in candidates)
            {
                var text = $"{catalog.NameFor(c.Table)}  ·  từ {planner.AliasOf(c.Parent)}: {planner.Describe(c)}{Comment(c.Table.Comment)}";
                list.Children.Add(Check(text, false, () => planner.Add(c)));
            }
            preview.Text = planner.Sql(commentNames.IsChecked == true);
        }

        CheckBox Check(string text, bool isChecked, Action change)
        {
            var box = new CheckBox
            {
                IsChecked = isChecked,
                Content = new TextBlock { Text = text, TextTrimming = TextTrimming.CharacterEllipsis },
                MinHeight = 28,
                Padding = new Thickness(6, 4, 0, 0),
            };
            ToolTipService.SetToolTip(box, text);
            AutomationProperties.SetName(box, text);
            box.Click += (_, _) =>
            {
                change();
                Refresh();
            };
            return box;
        }

        commentNames.Click += (_, _) => preview.Text = planner.Sql(commentNames.IsChecked == true);
        Refresh();

        var panel = new StackPanel
        {
            Spacing = 8,
            Width = 760,
            Children =
            {
                new TextBlock
                {
                    // 1 dòng cho cửa sổ thấp; quy tắc JOIN đầy đủ ở F1
                    Text = $"Bảng gốc: {catalog.NameFor(table)} {planner.RootAlias}{Comment(table.Comment)} · lên bảng cha qua khoá NOT NULL = JOIN, còn lại LEFT JOIN",
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    Opacity = 0.8,
                },
                new Border
                {
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(4),
                    BorderBrush = (Brush)Application.Current.Resources["CardStrokeColorDefaultBrush"],
                    Padding = new Thickness(8, 4, 8, 4),
                    Child = new ScrollViewer { Content = list, MaxHeight = 160, VerticalScrollBarVisibility = ScrollBarVisibility.Auto },
                },
                commentNames,
                preview,
            },
        };
        var dialog = new ContentDialog
        {
            XamlRoot = root,
            Title = $"Dựng SELECT từ {catalog.NameFor(table)}",
            Content = new ScrollViewer { Content = panel, VerticalScrollBarVisibility = ScrollBarVisibility.Auto },
            PrimaryButtonText = "Mở ở Chạy SQL",
            SecondaryButtonText = "Chép câu",
            CloseButtonText = "Đóng",
            DefaultButton = ContentDialogButton.Primary,
        };
        dialog.Resources["ContentDialogMaxWidth"] = 900.0;
        var result = await dialog.ShowAsync();
        var sql = planner.Sql(commentNames.IsChecked == true);
        return result switch
        {
            ContentDialogResult.Primary => (SelectBuilderAction.Open, sql),
            ContentDialogResult.Secondary => (SelectBuilderAction.Copy, sql),
            _ => (SelectBuilderAction.Cancel, sql),
        };
    }

    private static TextBlock Header(string text) =>
        new() { Text = text, FontWeight = Microsoft.UI.Text.FontWeights.SemiBold, Margin = new Thickness(0, 6, 0, 2), TextWrapping = TextWrapping.Wrap };

    private static string Comment(string comment)
    {
        var first = comment.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.Trim();
        return string.IsNullOrEmpty(first) ? string.Empty : $"  ({first})";
    }
}

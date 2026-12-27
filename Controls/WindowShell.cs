using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace WinTP;

public sealed partial class MainWindow
{
    private Grid Root;
    private Grid Nav;
    private readonly Dictionary<Button, Border> _navMarks = new();
    private Button BenchItem, InspectItem, WelcomeItem, InventoryItem, TestItem, ResultsItem, SettingsItem;
    private TextBlock Heading;
    private ContentControl PageContent;

    private void SelectNavigation(string page)
    {
        foreach (var pair in _navMarks)
            pair.Value.Visibility = pair.Key.Tag?.ToString() == page ? Visibility.Visible : Visibility.Collapsed;
    }

    private void BuildShell()
    {
        Button Item(string text, string tag, string glyph, bool enabled = true)
        {
            var button = new Button { Tag = tag, IsEnabled = enabled, MinWidth = 0, MinHeight = 40, Padding = new Thickness(5, 6, 5, 6), HorizontalAlignment = HorizontalAlignment.Stretch };
            button.Content = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 8,
                Children = { new FontIcon { Glyph = glyph }, new TextBlock { Text = text, VerticalAlignment = VerticalAlignment.Center } }
            };
            button.Click += (_, _) => OnNavigationClick(button);
            return button;
        }

        Nav = new Grid { ColumnSpacing = 6, RowSpacing = 4 };
        InspectItem = Item("验机工具", "inspect", "\uE90F");
        BenchItem = Item("性能测试", "bench", "\uE9D9");
        WelcomeItem = Item("键盘检测", "welcome", "\uE765");
        InventoryItem = Item("设备信息", "inventory", "\uE7F8", false);
        TestItem = Item("逐键测试", "test", "\uE768", false);
        ResultsItem = Item("键盘结果", "results", "\uE73E", false);
        SettingsItem = Item("设置", "settings", "\uE713");
        var items = new[] { BenchItem, InspectItem, WelcomeItem, InventoryItem, TestItem, ResultsItem, SettingsItem };
        foreach (var item in items)
        {
            var mark = new Border { Height = 3, Width = 36, CornerRadius = new CornerRadius(2),
                Background = _toolAccent, VerticalAlignment = VerticalAlignment.Bottom, IsHitTestVisible = false };
            _navMarks.Add(item, mark);
            Nav.Children.Add(new Grid { Children = { item, mark } });
        }
        void ReflowNav(double width)
        {
            int columns = width >= 800 ? 7 : width >= 462 ? 4 : width >= 342 ? 3 : 2;
            if (Nav.ColumnDefinitions.Count == columns) return;
            Nav.ColumnDefinitions.Clear(); Nav.RowDefinitions.Clear();
            for (int i = 0; i < columns; i++) Nav.ColumnDefinitions.Add(new ColumnDefinition());
            for (int i = 0; i < items.Length; i++)
            {
                if (i % columns == 0) Nav.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                var host = (Grid)Nav.Children[i];
                Grid.SetRow(host, i / columns); Grid.SetColumn(host, i % columns);
            }
        }
        ReflowNav(1000);
        Nav.SizeChanged += (_, e) => ReflowNav(e.NewSize.Width);

        Heading = Text("快速性能测试", 26);
        Heading.FontWeight = Microsoft.UI.Text.FontWeights.SemiBold;
        PageContent = new ContentControl { HorizontalContentAlignment = HorizontalAlignment.Stretch, VerticalContentAlignment = VerticalAlignment.Stretch };
        var content = new Grid { Padding = new Thickness(24, 8, 24, 16), RowSpacing = 14 };
        content.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        content.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        content.Children.Add(Heading);
        Grid.SetRow(Nav, 1);
        content.Children.Add(Nav);
        Grid.SetRow(PageContent, 2);
        content.Children.Add(PageContent);
        Root.Children.Add(content);
        Root.Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
    }
}
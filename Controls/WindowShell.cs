using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace WinTP;

public sealed partial class MainWindow
{
    private Grid Root;
    private NavigationView Nav;
    private NavigationViewItem BenchItem, WelcomeItem, InventoryItem, TestItem, ResultsItem;
    private TextBlock Heading;
    private ContentControl PageContent;

    // Build the native control shell after the Window content has initialized.
    private void BuildShell()
    {
        NavigationViewItem Item(string text, string tag, string glyph, bool enabled = true) => new()
        {
            Content = text, Tag = tag, IsEnabled = enabled, Icon = new FontIcon { Glyph = glyph }
        };
        Nav = new NavigationView
        {
            PaneDisplayMode = NavigationViewPaneDisplayMode.Top,
            IsBackButtonVisible = NavigationViewBackButtonVisible.Collapsed,
            IsSettingsVisible = true
        };
        BenchItem = Item("性能测试", "bench", "\uE9D9");
        WelcomeItem = Item("键盘检测", "welcome", "\uE765");
        InventoryItem = Item("设备信息", "inventory", "\uE7F8", false);
        TestItem = Item("逐键测试", "test", "\uE768", false);
        ResultsItem = Item("键盘结果", "results", "\uE73E", false);
        foreach (var item in new[] { BenchItem, WelcomeItem, InventoryItem, TestItem, ResultsItem }) Nav.MenuItems.Add(item);
        Heading = Text("快速性能测试", 26);
        Heading.FontWeight = Microsoft.UI.Text.FontWeights.SemiBold;
        PageContent = new ContentControl
        {
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            VerticalContentAlignment = VerticalAlignment.Stretch
        };
        var content = new Grid { Padding = new Thickness(24, 8, 24, 16), RowSpacing = 14 };
        content.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        content.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        content.Children.Add(Heading);
        Grid.SetRow(PageContent, 1);
        content.Children.Add(PageContent);
        Nav.Content = content;
        Root.Children.Add(Nav);
        Root.Style = (Style)Application.Current.Resources["WindowSurfaceStyle"];
    }
}
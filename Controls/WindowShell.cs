using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace WinTP;

public sealed partial class MainWindow
{
    private Grid Root;
    private StackPanel Nav;
    private Button BenchItem, WelcomeItem, InventoryItem, TestItem, ResultsItem, SettingsItem;
    private TextBlock Heading;
    private ContentControl PageContent;

    private void BuildShell()
    {
        Button Item(string text, string tag, string glyph, bool enabled = true)
        {
            var button = new Button { Tag = tag, IsEnabled = enabled, MinWidth = 118, MinHeight = 42, Padding = new Thickness(10, 6, 10, 6) };
            button.Content = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 8,
                Children = { new FontIcon { Glyph = glyph }, new TextBlock { Text = text, VerticalAlignment = VerticalAlignment.Center } }
            };
            button.Click += (_, _) => OnNavigationClick(button);
            return button;
        }

        Nav = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
        BenchItem = Item("性能测试", "bench", "\uE9D9");
        WelcomeItem = Item("键盘检测", "welcome", "\uE765");
        InventoryItem = Item("设备信息", "inventory", "\uE7F8", false);
        TestItem = Item("逐键测试", "test", "\uE768", false);
        ResultsItem = Item("键盘结果", "results", "\uE73E", false);
        SettingsItem = Item("设置", "settings", "\uE713");
        foreach (var item in new[] { BenchItem, WelcomeItem, InventoryItem, TestItem, ResultsItem, SettingsItem }) Nav.Children.Add(item);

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
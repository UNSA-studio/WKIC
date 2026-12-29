using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace WinTP;

public sealed partial class MainWindow
{
    private MouseSample _mouse = new();
    private TouchSample _touch = new();
    private TextBlock _touchText, _mouseText;

    private void ClearHeldPointers()
    {
        _mouse.LostCapture(); _touch.ReleaseAll();
        if (_page != "inspect" || _closed) return;
        if (_tool == InspectionKind.Touch && _touchText != null) _touchText.Text = "当前 0 指 · " + _touch.Describe();
        if (_tool == InspectionKind.Mouse && _mouseText != null) _mouseText.Text = "请在此区域按键、滚动或同时按住多个键";
        RefreshInspection();
    }

    private void RecordMouseSample()
    {
        _inspections.Record(InspectionKind.Mouse, new(Finding.Waiting, _mouse.Describe()));
        RefreshInspection();
    }

    private FrameworkElement MouseTool()
    {
        var caption = _mouseText = Text("请在此区域按键、滚动或同时按住多个键", 16);
        caption.TextAlignment = TextAlignment.Center;
        caption.HorizontalAlignment = HorizontalAlignment.Center; caption.VerticalAlignment = VerticalAlignment.Center;
        caption.IsHitTestVisible = false;
        var pad = new Border
        {
            Height = 136, BorderBrush = _toolAccent, BorderThickness = new Thickness(1),
            Background = new SolidColorBrush(Color.FromArgb(24, 94, 162, 208)), CornerRadius = new CornerRadius(8),
            Child = caption, Padding = new Thickness(12)
        };
        var sample = _mouse;
        bool CurrentPad() => _page == "inspect" && !SequenceVisible && _tool == InspectionKind.Mouse &&
            sample == _mouse && ReferenceEquals(caption, _mouseText) && !InspectionBusy;
        void Record()
        {
            string[] names = { "左键", "右键", "中键", "侧键 1", "侧键 2" };
            caption.Text = sample.Held == 0 ? "无按键按住" : "按住：" + string.Join(" + ", names.Where((_, i) => (sample.Held & 1 << i) != 0));
            RecordMouseSample();
        }
        void ButtonChange(object sender, PointerRoutedEventArgs e)
        {
            if (!CurrentPad()) return;
            var point = e.GetCurrentPoint(pad);
            if (point.PointerDeviceType != PointerDeviceType.Mouse) return;
            var update = point.Properties.PointerUpdateKind;
            int index = update switch
            {
                PointerUpdateKind.LeftButtonPressed or PointerUpdateKind.LeftButtonReleased => 0,
                PointerUpdateKind.RightButtonPressed or PointerUpdateKind.RightButtonReleased => 1,
                PointerUpdateKind.MiddleButtonPressed or PointerUpdateKind.MiddleButtonReleased => 2,
                PointerUpdateKind.XButton1Pressed or PointerUpdateKind.XButton1Released => 3,
                PointerUpdateKind.XButton2Pressed or PointerUpdateKind.XButton2Released => 4,
                _ => -1
            };
            if (index < 0) return;
            bool down = update is PointerUpdateKind.LeftButtonPressed or PointerUpdateKind.RightButtonPressed or
                PointerUpdateKind.MiddleButtonPressed or PointerUpdateKind.XButton1Pressed or PointerUpdateKind.XButton2Pressed;
            if (down ? !sample.Press(index, point.Timestamp) : !sample.Release(index)) return;
            e.Handled = true;
            if (down) pad.CapturePointer(e.Pointer);
            Record();
        }
        void Lost(object sender, PointerRoutedEventArgs e)
        {
            if (CurrentPad() && e.Pointer.PointerDeviceType == PointerDeviceType.Mouse && sample.Held != 0)
            {
                sample.LostCapture(); caption.Text = "失去捕获 · 未补计松开"; RefreshInspection();
            }
        }
        pad.PointerPressed += ButtonChange;
        // With another button already held, WinUI reports changes in PointerMoved.
        pad.PointerMoved += ButtonChange; pad.PointerReleased += ButtonChange;
        pad.PointerCanceled += Lost; pad.PointerCaptureLost += Lost;
        pad.PointerWheelChanged += (_, e) =>
        {
            var point = e.GetCurrentPoint(pad);
            if (!CurrentPad() || point.PointerDeviceType != PointerDeviceType.Mouse) return;
            var properties = point.Properties;
            sample.Wheel(properties.MouseWheelDelta, properties.IsHorizontalMouseWheel);
            e.Handled = true; Record();
        };
        pad.RightTapped += (_, e) => e.Handled = true;
        return Stack(Text("在下方区域试左、右、中键、两个侧键和滚轮。对照按下与松开次数，看是否漏按或多触发。"), pad,
            Text($"请慢速单击。两次完整点击的按下间隔 ≤ {MouseSample.RapidMs} ms 会提示复测，不直接判坏。滚轮显示原始增量。若松开次数缺失，请重置后再试。", 13));
    }

    private FrameworkElement TouchTool()
    {
        var sample = _touch;
        var pad = new Grid
        {
            Height = 185, ColumnSpacing = 3, RowSpacing = 3, ManipulationMode = ManipulationModes.None,
            Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent)
        };
        var empty = new SolidColorBrush(Color.FromArgb(48, 125, 135, 145));
        for (int i = 0; i < TouchSample.Columns; i++) pad.ColumnDefinitions.Add(new ColumnDefinition());
        for (int i = 0; i < TouchSample.Rows; i++) pad.RowDefinitions.Add(new RowDefinition());
        for (int i = 0; i < TouchSample.Cells; i++)
        {
            var block = new Border { Background = sample.Visited(i) ? _toolAccent : empty, CornerRadius = new CornerRadius(4), IsHitTestVisible = false };
            Grid.SetColumn(block, i % TouchSample.Columns); Grid.SetRow(block, i / TouchSample.Columns); pad.Children.Add(block);
        }
        var label = _touchText = Text("当前 0 指 · " + sample.Describe(), 16);
        void Draw()
        {
            label.Text = $"当前 {sample.Active} 指 · {sample.Describe()}";
            _inspections.Record(InspectionKind.Touch, new(Finding.Waiting, sample.Describe()));
            RefreshInspection();
        }
        bool Valid(PointerRoutedEventArgs e) => e.Pointer.PointerDeviceType == PointerDeviceType.Touch &&
            _tool == InspectionKind.Touch && _page == "inspect" && !SequenceVisible &&
            ReferenceEquals(label, _touchText) && sample == _touch && !InspectionBusy;
        bool Visit(PointerPoint point)
        {
            int hit = sample.Visit(point.PointerId, point.Position.X / pad.ActualWidth, point.Position.Y / pad.ActualHeight);
            if (hit < 0) return false;
            ((Border)pad.Children[hit]).Background = _toolAccent;
            return true;
        }
        pad.PointerPressed += (_, e) =>
        {
            if (!Valid(e)) return;
            if (!pad.CapturePointer(e.Pointer)) return;
            sample.Begin(e.Pointer.PointerId); Visit(e.GetCurrentPoint(pad)); Draw(); e.Handled = true;
        };
        pad.PointerMoved += (_, e) =>
        {
            if (!Valid(e) || sample.Active == 0) return;
            bool changed = false;
            foreach (var point in e.GetIntermediatePoints(pad)) changed |= Visit(point);
            if (changed) Draw();
            e.Handled = true;
        };
        void End(object sender, PointerRoutedEventArgs e)
        {
            if (!Valid(e)) return;
            int active = sample.Active;
            sample.End(e.Pointer.PointerId);
            if (active != sample.Active) Draw();
        }
        pad.PointerReleased += End; pad.PointerCanceled += End; pad.PointerCaptureLost += End;
        return Stack(Text("用手指同时触碰，再划过所有格子检查断触。只统计本区域的触屏事件，不把鼠标、触控板或笔当作手指。"), pad,
            label, Text("覆盖全部格子后可人工确认。峰值是实际观察到的同时触点数，不是硬件上限。", 13));
    }
}

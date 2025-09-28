using System.Windows;
using System.Windows.Input;

namespace SpoofDendrologist.Views;

public partial class FullInfoView : Window
{
    public FullInfoView()
    {
        InitializeComponent();
    }
    private void Resize_Click(object sender, RoutedEventArgs e) =>
        WindowState = WindowState == WindowState.Normal ? WindowState.Maximized : WindowState.Normal;

    private void Hide_Click(object sender, RoutedEventArgs e) =>
        WindowState = WindowState.Minimized;

    public void Drag_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) =>
        DragMove();
}

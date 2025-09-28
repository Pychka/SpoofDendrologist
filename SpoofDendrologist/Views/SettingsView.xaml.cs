using System.Windows;
using System.Windows.Input;

namespace SpoofDendrologist.Views;
public partial class SettingsView : Window
{
    public SettingsView()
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

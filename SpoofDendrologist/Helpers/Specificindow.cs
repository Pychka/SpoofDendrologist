using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SpoofDendrologist.Helpers;

internal abstract class SpecificWindow : Window
{
    private void Resize_Click(object sender, RoutedEventArgs e) =>
        WindowState = WindowState == WindowState.Normal ? WindowState.Maximized : WindowState.Normal;

    private void Hide_Click(object sender, RoutedEventArgs e) =>
        WindowState = WindowState.Minimized;

    public void Drag_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) =>
            DragMove();
}

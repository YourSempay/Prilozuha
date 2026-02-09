using Avalonia.Controls;
using Avalonia.Interactivity;

namespace AvaloniaApplication5.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
    }

    private void Autorization(object? sender, RoutedEventArgs e)
    {
        Window Opn = new MainWindow();
        
        Opn.Show();
    }
}
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ShopClassLibrary.Models;

namespace ShopForTest;

public partial class Menu : Window
{
    private User _currentUser;
    public Menu()
    {
        InitializeComponent();
    }
    public Menu(User user)
    {
        InitializeComponent();
        _currentUser = user;
        if (user.RoleId == 1)
        {
            WarehouseBtn.IsVisible = false;
            AddProductsBtn.IsVisible = false;
        }
        userName.Text = user.FullName;
    }

    private void ProductsBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        userControl.Content = new ProductsUC(_currentUser);

    }

    private void OrdersBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        userControl.Content = new OrdersUC(_currentUser);
    }

    private void CloseBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Window main = new MainWindow();
        main.Show();
        this.Close();
    }

    private void ReviewsBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        userControl.Content = new ReviewUC(_currentUser);
    }

    private void WarehouseBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        userControl.Content = new WarehouseUC();
    }

    private void ProfileBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        userControl.Content = new ProfileUC(_currentUser);
    }

    private void CartBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        userControl.Content = new CartUC(_currentUser);
    }

    private void AddProductsBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        userControl.Content = new addProductUC();
    }
}
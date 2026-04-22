using Avalonia.Controls;
using Avalonia.Controls.Selection;
using ShopClassLibrary.Context;
using ShopClassLibrary.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ShopForTest;

public partial class OrdersUC : UserControl
{
    private readonly User _currentUser;

    public OrdersUC()
    {
        InitializeComponent();
    }

    public OrdersUC(User user)
    {
        InitializeComponent();

        _currentUser = user;

        LoadOrders();
    }

    private async void LoadOrders()
    {
        using var context = new InternetShopContext();

        var orders = await context.Orders
            .Include(x => x.Status)
            .Where(x => x.UserId == _currentUser.UserId)
            .OrderByDescending(x => x.OrderId)
            .ToListAsync();

        OrdersList.ItemsSource = orders;
    }

    private void OrdersList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (OrdersList.SelectedItem is Order order)
        {
            var wnd = new OrderDetails(order.OrderId);
            wnd.Show();
        }
    }
}
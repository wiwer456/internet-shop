using Avalonia.Controls;
using Microsoft.EntityFrameworkCore;
using ShopClassLibrary.Context;
using ShopClassLibrary.Models;
using System;
using System.Linq;

namespace ShopForTest;

public partial class OrderDetails : Window
{
    private readonly int _orderId;

    public OrderDetails()
    {
        InitializeComponent();
    }

    public OrderDetails(int orderId)
    {
        InitializeComponent();

        _orderId = orderId;

        LoadData();
    }

    private async void LoadData()
    {
        using var context = new InternetShopContext();

        var order = await context.Orders
            .Include(x => x.Status)
            .FirstOrDefaultAsync(x => x.OrderId == _orderId);

        var items = await context.OrderItems
            .Include(x => x.Product)
            .Where(x => x.OrderId == _orderId)
            .ToListAsync();

        if (order == null)
            return;

        
        OrderInfo.Text = $"Заказ №{order.OrderId} на сумму {order.TotalPrice} ₽ от {order.CreatedAt?.ToString("dd.MM.yyyy HH:mm")}";
        OrderStatus.Text = $"Статус: {order.Status.StatusName}";

        ItemsList.ItemsSource = items;
    }
}
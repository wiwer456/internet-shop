using Avalonia.Controls;
using Avalonia.Interactivity;
using ShopClassLibrary.Context;
using ShopClassLibrary.Models;
using ShopForTest.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace ShopForTest;

public partial class CartUC : UserControl
{
    private readonly User _currentUser;

    public CartUC()
    {
        InitializeComponent();
    }

    public CartUC(User user)
    {
        InitializeComponent();

        _currentUser = user;

        CartList.ItemsSource = CartService.CartItems;
        RefreshCart();
    }

    private void RefreshCart()
    {
        CartList.ItemsSource = null;
        CartList.ItemsSource = CartService.CartItems;

        TotalText.Text = $"Итого: {CartService.TotalPrice} ₽";
    }

    private void Remove_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is Product product)
        {
            CartService.CartItems.Remove(product);
            RefreshCart();
        }
    }

    private async void MakeOrder_Click(object? sender, RoutedEventArgs e)
    {
        if (!CartService.CartItems.Any())
            return;

        using var context = new InternetShopContext();

        var grouped = CartService.CartItems
            .GroupBy(x => x.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                Quantity = g.Count(),
                Product = g.First()
            })
            .ToList();

        foreach (var item in grouped)
        {
            int totalStock = context.Stocks
                .Where(s => s.ProductId == item.ProductId)
                .Sum(s => s.Quantity);

            if (totalStock < item.Quantity)
            {
                await ShowMessageAsync(
                    $"Недостаточно товара:\n{item.Product.Name}\n" +
                    $"Нужно: {item.Quantity}, доступно: {totalStock}"
                );
                return;
            }
        }

        var order = new Order
        {
            UserId = _currentUser.UserId,
            StatusId = 1,
            TotalPrice = CartService.TotalPrice
        };

        context.Orders.Add(order);
        await context.SaveChangesAsync();

        foreach (var item in grouped)
        {
            int remaining = item.Quantity;

            var stocks = context.Stocks
                .Where(s => s.ProductId == item.ProductId && s.Quantity > 0)
                .OrderByDescending(s => s.Quantity)
                .ToList();

            foreach (var stock in stocks)
            {
                if (remaining <= 0)
                    break;

                int take = Math.Min(stock.Quantity, remaining);

                stock.Quantity -= take;
                remaining -= take;
            }

            context.OrderItems.Add(new OrderItem
            {
                OrderId = order.OrderId,
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                Price = item.Product.Price
            });
        }

        await context.SaveChangesAsync();

        CartService.CartItems.Clear();

        RefreshCart();

        await ShowMessageAsync("Заказ успешно оформлен");
    }
    private async Task ShowMessageAsync(string text)
    {
        var window = new Window
        {
            Width = 350,
            Height = 170,
            RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Light,
            Title = "Сообщение",
            Content = new TextBlock
            {
                Text = text
            }
        };

        await window.ShowDialog((Window)this.VisualRoot);
    }
}
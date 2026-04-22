using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using ShopClassLibrary.Context;
using ShopClassLibrary.Models;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace ShopForTest
{
    public partial class WarehouseUC : UserControl
    {
        public ObservableCollection<WarehouseViewModel> Warehouses { get; } = new();
        public ObservableCollection<StockViewModel> Products { get; } = new();

        private WarehouseViewModel? _selectedWarehouse;

        public WarehouseUC()
        {
            InitializeComponent();
            DataContext = this;

            _ = LoadWarehousesAsync();
        }

        private async Task LoadWarehousesAsync()
        {
            using var context = new InternetShopContext();
            var warehouses = await context.Warehouses.ToListAsync();

            Warehouses.Clear();
            foreach (var w in warehouses)
            {
                Warehouses.Add(new WarehouseViewModel
                {
                    WarehouseId = w.WarehouseId,
                    Name = w.Name
                });
            }
        }

        private async void Warehouse_Checked(object? sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && rb.Tag is WarehouseViewModel warehouse)
            {
                _selectedWarehouse = warehouse;
                await LoadProductsAsync();
            }
        }

        private async Task LoadProductsAsync()
        {
            if (_selectedWarehouse == null)
                return;

            using var context = new InternetShopContext();

            var products = await context.Products.ToListAsync();
            var stocks = await context.Stocks
                .Where(s => s.WarehouseId == _selectedWarehouse.WarehouseId)
                .ToListAsync();

            Products.Clear();

            foreach (var p in products)
            {
                var stock = stocks.FirstOrDefault(s => s.ProductId == p.ProductId);

                Products.Add(new StockViewModel
                {
                    ProductId = p.ProductId,
                    ProductName = p.Name,
                    Quantity = stock?.Quantity ?? 0
                });
            }
        }

        private void Product_Selected(object? sender, SelectionChangedEventArgs e)
        {
            if (ProductsList.SelectedItem is StockViewModel item)
            {
                SelectedProductName.Text = item.ProductName;
                QuantityBox.Text = item.Quantity.ToString();
            }
        }

        private async void Save_Click(object? sender, RoutedEventArgs e)
        {
            if (_selectedWarehouse == null || ProductsList.SelectedItem is not StockViewModel item)
                return;

            if (!int.TryParse(QuantityBox.Text, out int newQuantity) || newQuantity < 0)
                return;

            using var context = new InternetShopContext();

            var stock = await context.Stocks
                .FirstOrDefaultAsync(s =>
                    s.ProductId == item.ProductId &&
                    s.WarehouseId == _selectedWarehouse.WarehouseId);

            if (stock == null)
            {
                stock = new Stock
                {
                    ProductId = item.ProductId,
                    WarehouseId = _selectedWarehouse.WarehouseId,
                    Quantity = newQuantity
                };
                context.Stocks.Add(stock);
            }
            else
            {
                stock.Quantity = newQuantity;
                context.Stocks.Update(stock);
            }

            await context.SaveChangesAsync();

            await LoadProductsAsync();
        }
    }

    public class StockViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = "";
        public int Quantity { get; set; }
    }

    public class WarehouseViewModel
    {
        public int WarehouseId { get; set; }
        public string Name { get; set; } = "";
        public bool IsSelected { get; set; }
    }
}
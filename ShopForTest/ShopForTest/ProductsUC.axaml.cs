using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Input;
using ShopClassLibrary.Context;
using ShopClassLibrary.Models;
using ShopClassLibrary.Repositories;
using ShopForTest.Services;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace ShopForTest
{
    public partial class ProductsUC : UserControl
    {
        private readonly User _currentUser;

        private List<Product> _allProducts = new();

        public ObservableCollection<ProductCardVM> Products { get; } = new();

        public ProductsUC()
        {
            InitializeComponent();
            DataContext = this;
            LoadProducts();
        }

        public ProductsUC(User user)
        {
            InitializeComponent();
            DataContext = this;
            _currentUser = user;
            LoadProducts();
        }

        private async void LoadProducts()
        {
            using var context = new InternetShopContext();

            var repo = new ProductRepository(context);
            var favRepo = new FavoriteRepository(context);

            _allProducts = (await repo.GetAllAsync()).ToList();

            var favIds = new List<int>();

            if (_currentUser != null)
            {
                favIds = (await favRepo.GetUserFavoritesAsync(_currentUser.UserId))
                    .Select(x => x.ProductId)
                    .ToList();
            }

            Products.Clear();

            foreach (var item in _allProducts)
            {
                Products.Add(new ProductCardVM
                {
                    Product = item,
                    FavoriteIcon = favIds.Contains(item.ProductId) ? "★" : "☆",
                    Quantity = 1
                });
            }

            ApplyFilters();
        }

        private void ApplyFilters()
        {
            IEnumerable<ProductCardVM> result = Products;

            string search = SearchBox.Text?.ToLower() ?? "";

            if (!string.IsNullOrWhiteSpace(search))
                result = result.Where(x =>
                    x.Product.Name.ToLower().Contains(search));

            if (FavoriteOnlyBox.IsChecked == true)
                result = result.Where(x => x.FavoriteIcon == "★");

            switch (SortBox.SelectedIndex)
            {
                case 1:
                    result = result.OrderBy(x => x.Product.Price);
                    break;

                case 2:
                    result = result.OrderByDescending(x => x.Product.Price);
                    break;

                case 3:
                    result = result.OrderBy(x => x.Product.Name);
                    break;
            }

            ProductsList.ItemsSource = result.ToList();
        }

        private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SortBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void FavoriteOnlyBox_Checked(object? sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void FavoriteOnlyBox_Unchecked(object? sender, RoutedEventArgs e)
        {
            ApplyFilters();
        }

        private void ShowCartEditor_Click(object? sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                btn.IsVisible = false;

                var parent = btn.Parent as Panel;
                var editor = parent?.Children
                    .OfType<StackPanel>()
                    .FirstOrDefault(x => x.Name == "addPanel");

                if (editor != null)
                    editor.IsVisible = true;
            }
        }

        private void Plus_Click(object? sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is ProductCardVM vm)
            {
                vm.Quantity++;

                var panel = btn.Parent as Panel;
                var box = panel?.Children
                    .OfType<TextBox>()
                    .FirstOrDefault();

                if (box != null)
                    box.Text = vm.Quantity.ToString();
            }
        }

        private void Minus_Click(object? sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is ProductCardVM vm)
            {
                if (vm.Quantity > 1)
                    vm.Quantity--;

                var panel = btn.Parent as Panel;
                var box = panel?.Children
                    .OfType<TextBox>()
                    .FirstOrDefault();

                if (box != null)
                    box.Text = vm.Quantity.ToString();
            }
        }

        private void ConfirmCart_Click(object? sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is ProductCardVM vm)
            {
                var panel = btn.Parent as Panel;

                var box = panel?.Children
                    .OfType<TextBox>()
                    .FirstOrDefault();

                if (box != null)
                {
                    if (int.TryParse(box.Text, out int q))
                    {
                        if (q > 0)
                            vm.Quantity = q;
                    }
                }

                for (int i = 0; i < vm.Quantity; i++)
                    CartService.CartItems.Add(vm.Product);

                vm.Quantity = 1;

                if (box != null)
                    box.Text = "1";

                if (panel != null)
                    panel.IsVisible = false;

                var parent = panel?.Parent as Panel;
                var cartBtn = parent?.Children
                    .OfType<Button>()
                    .FirstOrDefault(x => x.Content?.ToString() == "В корзину");

                if (cartBtn != null)
                    cartBtn.IsVisible = true;
            }
        }

        private async void Favorite_Click(object? sender, RoutedEventArgs e)
        {
            if (_currentUser == null)
                return;

            if (sender is Button btn && btn.Tag is ProductCardVM vm)
            {
                using var context = new InternetShopContext();
                var repo = new FavoriteRepository(context);

                bool isFav = await repo.IsFavoriteAsync(
                    _currentUser.UserId,
                    vm.Product.ProductId);

                if (isFav)
                {
                    await repo.RemoveFromFavoritesAsync(
                        _currentUser.UserId,
                        vm.Product.ProductId);

                    vm.FavoriteIcon = "☆";
                }
                else
                {
                    await repo.AddToFavoritesAsync(
                        _currentUser.UserId,
                        vm.Product.ProductId);

                    vm.FavoriteIcon = "★";
                }

                Refresh();
            }
        }

        private void Image_Click(object? sender, PointerPressedEventArgs e)
        {
            if (sender is Control c && c.Tag is ProductCardVM vm)
            {
                var wnd = new Window
                {
                    Width = 700,
                    Height = 500,
                    Title = "ProductInfo",
                    Content = new ProductInfoUC(_currentUser, vm.Product)
                };

                wnd.Show();
            }
        }

        private void Refresh()
        {
            ProductsList.ItemsSource = null;
            ApplyFilters();
        }
    }

    public class ProductCardVM
    {
        public Product Product { get; set; }

        public string FavoriteIcon { get; set; } = "☆";

        public int Quantity { get; set; } = 1;
    }
}
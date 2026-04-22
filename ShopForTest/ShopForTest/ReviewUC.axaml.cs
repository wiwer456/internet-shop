using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using ShopClassLibrary.Context;
using ShopClassLibrary.Models;
using ShopClassLibrary.Repositories;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace ShopForTest
{
    public partial class ReviewUC : UserControl
    {
        private User _currentUser;
        private int _selectedProductId;

        private List<Review> _allReviews = new();

        public ObservableCollection<Product> Products { get; } = new();
        public ObservableCollection<Review> Reviews { get; } = new();

        public ReviewUC()
        {
            InitializeComponent();
        }

        public ReviewUC(User currentUser)
        {
            InitializeComponent();

            _currentUser = currentUser;
            DataContext = this;

            SortBox.SelectedIndex = 0;

            _ = LoadAllProductsAsync();
        }

        public ReviewUC(int pid, User currentUser)
        {
            InitializeComponent();

            _currentUser = currentUser;
            _selectedProductId = pid;

            DataContext = this;

            ProductCombo.IsVisible = false;
            mo.IsVisible = false;

            SortBox.SelectedIndex = 0;

            _ = InitProductModeAsync(pid);
        }

        private async Task InitProductModeAsync(int pid)
        {
            await LoadAllProductsAsync();
            await LoadReviewsForProductAsync(pid);
        }

        private async Task LoadAllProductsAsync()
        {
            using var context = new InternetShopContext();

            var products = await context.Products.ToListAsync();

            Products.Clear();

            foreach (var item in products)
                Products.Add(item);
        }

        private async void ProductCombo_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (ProductCombo.SelectedItem is Product product)
                await LoadReviewsForProductAsync(product.ProductId);
        }

        private async Task LoadReviewsForProductAsync(int productId)
        {
            using var context = new InternetShopContext();

            var repo = new ReviewRepository(context);

            _allReviews = (await repo.GetByProductIdAsync(productId)).ToList();

            ApplyFilter();
        }

        private void ApplyFilter()
        {
            IEnumerable<Review> result = _allReviews;

            string search = SearchBox.Text?.ToLower() ?? "";

            if (!string.IsNullOrWhiteSpace(search))
            {
                result = result.Where(x =>
                    (x.Comment != null && x.Comment.ToLower().Contains(search)) ||
                    (x.User != null && x.User.Email.ToLower().Contains(search)));
            }

            switch (SortBox.SelectedIndex)
            {
                case 1:
                    result = result.OrderBy(x => x.Rating);
                    break;

                case 2:
                    result = result.OrderByDescending(x => x.Rating);
                    break;

                case 3:
                    result = result.OrderBy(x => x.User.Email);
                    break;
            }

            Reviews.Clear();

            foreach (var item in result)
                Reviews.Add(item);
        }

        private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void SortBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            ApplyFilter();
        }

        private async void AddReview_Click(object? sender, RoutedEventArgs e)
        {
            int productId;

            if (ProductCombo.IsVisible)
            {
                if (ProductCombo.SelectedItem is not Product product)
                    return;

                productId = product.ProductId;
            }
            else
            {
                productId = _selectedProductId;
            }

            if (!decimal.TryParse(RatingBox.Text, out decimal rating) ||
                rating < 1 || rating > 5)
            {
                await ShowMessageAsync("Оценка должна быть от 1 до 5");
                return;
            }

            using var context = new InternetShopContext();

            var review = new Review
            {
                ProductId = productId,
                UserId = _currentUser.UserId,
                Rating = rating,
                Comment = CommentBox.Text ?? "",
                CreatedAt = DateTime.Now
            };

            var repo = new ReviewRepository(context);

            await repo.AddAsync(review);

            RatingBox.Text = "";
            CommentBox.Text = "";

            await LoadReviewsForProductAsync(productId);
        }

        private async void ShowMyReviews_Click(object? sender, RoutedEventArgs e)
        {
            using var context = new InternetShopContext();

            var repo = new ReviewRepository(context);

            _allReviews = (await repo.GetByUserIdAsync(_currentUser.UserId)).ToList();

            ApplyFilter();
        }

        private async Task ShowMessageAsync(string text)
        {
            var wnd = new Window
            {
                Width = 300,
                Height = 150,
                RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Light,
                Content = new TextBlock
                {
                    Text = text,
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center
                }
            };

            await wnd.ShowDialog((Window)this.VisualRoot);
        }
    }
}
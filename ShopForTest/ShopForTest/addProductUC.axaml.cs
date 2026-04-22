using Avalonia.Controls;
using Avalonia.Interactivity;
using ShopClassLibrary.Context;
using ShopClassLibrary.Models;
using ShopClassLibrary.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AttributeEntity = ShopClassLibrary.Models.Attribute;

namespace ShopForTest
{
    public partial class addProductUC : UserControl
    {
        private List<TempAttr> _attrs = new();

        public addProductUC()
        {
            InitializeComponent();
            _ = LoadData();
        }

        private async Task LoadData()
        {
            using var context = new InternetShopContext();

            var catRepo = new ShopClassLibrary.Repositories.ShopClassLibrary.Repositories.CategoryRepository(context);
            var brandRepo = new BrandRepository(context);
            var attrRepo = new AttributeRepository(context);

            CategoryBox.ItemsSource = await catRepo.GetAllAsync();
            BrandBox.ItemsSource = await brandRepo.GetAllAsync();
            AttributeBox.ItemsSource = await attrRepo.GetAllAsync();
        }

        private void AddAttrToList_Click(object? sender, RoutedEventArgs e)
        {
            if (AttributeBox.SelectedItem is not AttributeEntity attr)
                return;

            if (string.IsNullOrWhiteSpace(AttributeValueBox.Text))
                return;

            _attrs.Add(new TempAttr
            {
                AttributeId = attr.AttributeId,
                Name = attr.AttributeName,
                Value = AttributeValueBox.Text
            });

            RefreshAttrList();

            AttributeValueBox.Text = "";
        }

        private void RefreshAttrList()
        {
            AttributesList.ItemsSource = null;
            AttributesList.ItemsSource =
                _attrs.Select(x => $"{x.Name}: {x.Value}").ToList();
        }

        private async void Create_Click(object? sender, RoutedEventArgs e)
        {
            try
            {
                if (CategoryBox.SelectedItem is not Category cat)
                    return;

                if (!decimal.TryParse(PriceBox.Text, out decimal price))
                    return;

                using var context = new InternetShopContext();

                var repo = new ProductRepository(context);

                Brand? brand = BrandBox.SelectedItem as Brand;

                var product = new Product
                {
                    Name = NameBox.Text ?? "",
                    Description = DescriptionBox.Text,
                    Price = price,
                    CategoryId = cat.CategoryId,
                    BrandId = brand?.BrandId,
                    CreatedAt = DateTime.Now
                };

                await repo.AddAsync(product);

                if (!string.IsNullOrWhiteSpace(ImageBox.Text))
                {
                    context.ProductImages.Add(new ProductImage
                    {
                        ProductId = product.ProductId,
                        ImageUrl = ImageBox.Text
                    });
                }

                foreach (var item in _attrs)
                {
                    context.ProductAttributes.Add(new ProductAttribute
                    {
                        ProductId = product.ProductId,
                        AttributeId = item.AttributeId,
                        Value = item.Value
                    });
                }

                await context.SaveChangesAsync();

                ResultText.Text = "Товар создан";

                ClearFields();
            }
            catch (Exception ex)
            {
                ResultText.Text = ex.Message;
            }
        }

        private void ClearFields()
        {
            NameBox.Text = "";
            PriceBox.Text = "";
            DescriptionBox.Text = "";
            ImageBox.Text = "";
            AttributeValueBox.Text = "";

            _attrs.Clear();
            RefreshAttrList();
        }

        private async void AddCategory_Click(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NewCategoryBox.Text))
                return;

            using var context = new InternetShopContext();

            var repo = new ShopClassLibrary.Repositories.ShopClassLibrary.Repositories.CategoryRepository(context);

            await repo.AddAsync(new Category
            {
                CategoryName = NewCategoryBox.Text
            });

            NewCategoryBox.Text = "";
            await LoadData();
        }

        private async void AddBrand_Click(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NewBrandBox.Text))
                return;

            using var context = new InternetShopContext();

            var repo = new BrandRepository(context);

            await repo.AddAsync(new Brand
            {
                BrandName = NewBrandBox.Text
            });

            NewBrandBox.Text = "";
            await LoadData();
        }

        private async void AddAttribute_Click(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NewAttributeBox.Text))
                return;

            using var context = new InternetShopContext();

            var repo = new AttributeRepository(context);

            await repo.AddAsync(new AttributeEntity
            {
                AttributeName = NewAttributeBox.Text
            });

            NewAttributeBox.Text = "";
            await LoadData();
        }
    }

    public class TempAttr
    {
        public int AttributeId { get; set; }
        public string Name { get; set; } = "";
        public string Value { get; set; } = "";
    }
}
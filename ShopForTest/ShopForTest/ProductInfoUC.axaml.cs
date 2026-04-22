using Avalonia.Controls;
using Avalonia.Media.Imaging;
using Microsoft.EntityFrameworkCore;
using ShopClassLibrary.Context;
using ShopClassLibrary.Models;
using System.Collections.Generic;
using System.Linq;

namespace ShopForTest;

public partial class ProductInfoUC : UserControl
{
    private readonly User _currentUser;
    private readonly Product _product;

    public ProductInfoUC()
    {
        InitializeComponent();
    }

    public ProductInfoUC(User user, Product product)
    {
        InitializeComponent();

        _currentUser = user;
        _product = product;

        LoadData();
    }

    private void LoadData()
    {
        ProductName.Text = _product.Name;
        ProductPrice.Text = $"{_product.Price} ₽";
        ProductDescription.Text = _product.Description;

        try
        {
            if (_product.ProductImages.Count > 0)
            {
                var url = _product.ProductImages.First().ImageUrl;
                ProductImage.Source = new Bitmap(url);
            }
        }
        catch { }

        LoadAttributes();

        ReviewsGR.Content = new ReviewUC(_product.ProductId, _currentUser);
    }

    private void LoadAttributes()
    {
        using var context = new InternetShopContext();

        var attrs = context.ProductAttributes
            .Include(x => x.Attribute)
            .Where(x => x.ProductId == _product.ProductId)
            .ToList();

        List<string> result = new();

        foreach (var item in attrs)
        {
            result.Add($"{item.Attribute.AttributeName}: {item.Value}");
        }

        AttributesList.ItemsSource = result;
    }
}
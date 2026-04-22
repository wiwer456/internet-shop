using ShopClassLibrary.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace ShopForTest.Services
{
    public static class CartService
    {
        public static ObservableCollection<Product> CartItems { get; } = new();

        public static decimal TotalPrice =>
            CartItems.Sum(p => p.Price);
    }
}
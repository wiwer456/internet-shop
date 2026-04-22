using Microsoft.EntityFrameworkCore;
using ShopClassLibrary.Context;
using ShopClassLibrary.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShopClassLibrary.Repositories
{
    public class FavoriteRepository
    {
        private readonly InternetShopContext _context;

        public FavoriteRepository(InternetShopContext context)
        {
            _context = context;
        }

        // Добавить продукт в избранное пользователя
        public async Task AddToFavoritesAsync(int userId, int productId)
        {
            var user = await _context.Users
                .Include(u => u.Products)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == productId);

            if (user != null && product != null && !user.Products.Contains(product))
            {
                user.Products.Add(product);
                await _context.SaveChangesAsync();
            }
        }

        // Удалить продукт из избранного
        public async Task RemoveFromFavoritesAsync(int userId, int productId)
        {
            var user = await _context.Users
                .Include(u => u.Products)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            var product = user?.Products.FirstOrDefault(p => p.ProductId == productId);

            if (user != null && product != null)
            {
                user.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
        }

        // Получить все избранные продукты пользователя
        public async Task<IEnumerable<Product>> GetUserFavoritesAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.Products)
            .ThenInclude(p => p.Category) // подгружаем связанные данные
                .Include(u => u.Products)
                    .ThenInclude(p => p.Brand)
                .Include(u => u.Products)
                    .ThenInclude(p => p.ProductImages)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            return user?.Products ?? new List<Product>();
        }

        // Проверить, находится ли продукт в избранном у пользователя
        public async Task<bool> IsFavoriteAsync(int userId, int productId)
        {
            var user = await _context.Users
                .Include(u => u.Products)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            return user != null && user.Products.Any(p => p.ProductId == productId);
        }

        // Очистить всё избранное пользователя
        public async Task ClearFavoritesAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.Products)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            if (user != null)
            {
                user.Products.Clear();
                await _context.SaveChangesAsync();
            }
        }

        // Получить количество избранных продуктов
        public async Task<int> GetFavoritesCountAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.Products)
                .FirstOrDefaultAsync(u => u.UserId == userId);

            return user?.Products.Count ?? 0;
        }
    }
}
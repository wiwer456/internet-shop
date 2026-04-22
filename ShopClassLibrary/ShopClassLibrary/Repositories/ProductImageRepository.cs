using Microsoft.EntityFrameworkCore;
using ShopClassLibrary.Context;
using ShopClassLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopClassLibrary.Repositories
{
    public class ProductImageRepository 
    {
        private readonly InternetShopContext _context;

        public ProductImageRepository(InternetShopContext context)
        {
            _context = context;
        }
        public async Task AddAsync(ProductImage image)
        {
            _context.ProductImages.Add(image);
            await _context.SaveChangesAsync();
        }
        public async Task<ProductImage?> GetByIdAsync(int id)
        {
            return await _context.ProductImages
                .Include(i => i.Product)
                .FirstOrDefaultAsync(i => i.ImageId == id);
        }
        public async Task<IEnumerable<ProductImage>> GetAllAsync()
        {
            return await _context.ProductImages
                .Include(i => i.Product)
                .OrderBy(i => i.ImageId)
                .ToListAsync();
        }
        public async Task<IEnumerable<ProductImage>> GetByProductIdAsync(int productId)
        {
            return await _context.ProductImages
                .Where(i => i.ProductId == productId)
                .ToListAsync();
        }
        public async Task UpdateAsync(ProductImage image)
        {
            _context.ProductImages.Update(image);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(ProductImage image)
        {
            _context.ProductImages.Remove(image);
            await _context.SaveChangesAsync();
        }
    }
}

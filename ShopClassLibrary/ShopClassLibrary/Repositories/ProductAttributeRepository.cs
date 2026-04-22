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
    public class ProductAttributeRepository
    {
        private readonly InternetShopContext _context;

        public ProductAttributeRepository(InternetShopContext context)
        {
            _context = context;
        }
        public async Task AddAsync(ProductAttribute productAttribute)
        {
            _context.ProductAttributes.Add(productAttribute);
            await _context.SaveChangesAsync();
        }
        public async Task<ProductAttribute?> GetByIdAsync(int productId, int attributeId)
        {
            return await _context.ProductAttributes
                .Include(pa => pa.Product)
                .Include(pa => pa.Attribute)
                .FirstOrDefaultAsync(pa =>
                    pa.ProductId == productId &&
                    pa.AttributeId == attributeId);
        }
        public async Task<IEnumerable<ProductAttribute>> GetByProductIdAsync(int productId)
        {
            return await _context.ProductAttributes
                .Include(pa => pa.Attribute)
                .Where(pa => pa.ProductId == productId)
                .ToListAsync();
        }
        public async Task UpdateAsync(ProductAttribute productAttribute)
        {
            _context.ProductAttributes.Update(productAttribute);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(ProductAttribute productAttribute)
        {
            _context.ProductAttributes.Remove(productAttribute);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int productId, int attributeId)
        {
            var entity = await GetByIdAsync(productId, attributeId);
            if (entity != null)
            {
                _context.ProductAttributes.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }
    }
}

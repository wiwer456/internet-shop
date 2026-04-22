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
    namespace ShopClassLibrary.Repositories
    {
        public class CategoryRepository
        {
            private readonly InternetShopContext _context;

            public CategoryRepository(InternetShopContext context)
            {
                _context = context;
            }
            public async Task AddAsync(Category category)
            {
                _context.Categories.Add(category);
                await _context.SaveChangesAsync();
            }
            public async Task<Category?> GetByIdAsync(int id)
            {
                return await _context.Categories
                    .Include(c => c.Products)
                    .FirstOrDefaultAsync(c => c.CategoryId == id);
            }
            public async Task<IEnumerable<Category>> GetAllAsync()
            {
                return await _context.Categories
                    .OrderBy(c => c.CategoryName)
                    .ToListAsync();
            }
            public async Task UpdateAsync(Category category)
            {
                _context.Categories.Update(category);
                await _context.SaveChangesAsync();
            }
            public async Task DeleteAsync(Category category)
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync();
            }
        }
    }
}

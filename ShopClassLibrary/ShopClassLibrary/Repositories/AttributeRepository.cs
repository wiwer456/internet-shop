using Microsoft.EntityFrameworkCore;
using ShopClassLibrary.Context;
using System.Xml.Linq;
using AttributeEntity = ShopClassLibrary.Models.Attribute;

namespace ShopClassLibrary.Repositories
{
    public class AttributeRepository
    {
        private readonly InternetShopContext _context;

        public AttributeRepository(InternetShopContext context)
        {
            _context = context;
        }

        public async Task AddAsync(AttributeEntity attribute)
        {
            _context.Attributes.Add(attribute);
            await _context.SaveChangesAsync();
        }

        public async Task<AttributeEntity?> GetByIdAsync(int id)
        {
            return await _context.Attributes
                .FirstOrDefaultAsync(a => a.AttributeId == id);
        }

        public async Task<IEnumerable<AttributeEntity>> GetAllAsync()
        {
            return await _context.Attributes
                .OrderBy(a => a.AttributeName)
                .ToListAsync();
        }

        public async Task UpdateAsync(AttributeEntity attribute)
        {
            _context.Attributes.Update(attribute);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(AttributeEntity attribute)
        {
            _context.Attributes.Remove(attribute);
            await _context.SaveChangesAsync();
        }
    }
}
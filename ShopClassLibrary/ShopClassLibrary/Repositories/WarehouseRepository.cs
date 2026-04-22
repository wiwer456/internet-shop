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
    public class WarehouseRepository 
    {
        private readonly InternetShopContext _context;

        public WarehouseRepository(InternetShopContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Warehouse warehouse)
        {
            _context.Warehouses.Add(warehouse);
            await _context.SaveChangesAsync();
        }
        public async Task<Warehouse?> GetByIdAsync(int id)
        {
            return await _context.Warehouses
                .Include(w => w.Stocks)
                .FirstOrDefaultAsync(w => w.WarehouseId == id);
        }
        public async Task<IEnumerable<Warehouse>> GetAllAsync()
        {
            return await _context.Warehouses
                .OrderBy(w => w.Name)
                .ToListAsync();
        }
        public async Task UpdateAsync(Warehouse warehouse)
        {
            _context.Warehouses.Update(warehouse);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(Warehouse warehouse)
        {
            _context.Warehouses.Remove(warehouse);
            await _context.SaveChangesAsync();
        }
    }
}

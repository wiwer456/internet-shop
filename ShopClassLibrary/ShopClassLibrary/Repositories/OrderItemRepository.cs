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
    public class OrderItemRepository
    {
        private readonly InternetShopContext _context;

        public OrderItemRepository(InternetShopContext context)
        {
            _context = context;
        }
        public async Task AddAsync(OrderItem orderItem)
        {
            _context.OrderItems.Add(orderItem);
            await _context.SaveChangesAsync();
        }
        public async Task<OrderItem?> GetByIdAsync(int orderId, int productId)
        {
            return await _context.OrderItems
                .Include(oi => oi.Product)
                .FirstOrDefaultAsync(oi =>
                    oi.OrderId == orderId &&
                    oi.ProductId == productId);
        }
        public async Task<IEnumerable<OrderItem>> GetByOrderIdAsync(int orderId)
        {
            return await _context.OrderItems
                .Include(oi => oi.Product)
                .Where(oi => oi.OrderId == orderId)
                .ToListAsync();
        }
        public async Task UpdateAsync(OrderItem orderItem)
        {
            _context.OrderItems.Update(orderItem);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(OrderItem orderItem)
        {
            _context.OrderItems.Remove(orderItem);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int orderId, int productId)
        {
            var item = await GetByIdAsync(orderId, productId);
            if (item != null)
            {
                _context.OrderItems.Remove(item);
                await _context.SaveChangesAsync();
            }
        }
    }
}

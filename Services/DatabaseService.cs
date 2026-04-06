using Microsoft.EntityFrameworkCore;
using ShoesShop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoesShop.Services
{
    internal class DatabaseService
    {
        private readonly AppDbContext _context;

        public DatabaseService()
        {
            _context = new AppDbContext();
        }

        public async Task<bool> TestConnection()
        {
            try
            {
                return await _context.Database.CanConnectAsync();
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public async Task<User?> GetUserByLoginPassword(string login, string password)
        {
            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Login == login && u.PasswordUser == password);
        }

        public async Task<List<Product>> GetAllProducts()
        {
            return await _context.Products
                .Include(p => p.NameProduct)
                .Include(p => p.Category)
                .Include(p => p.Producer)
                .Include(p => p.Supplier)
                .Include(p => p.Unit)
                .ToListAsync();
        }

    }
}

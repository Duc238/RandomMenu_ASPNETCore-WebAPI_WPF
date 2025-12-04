using API.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace API.Repositories
{
    public class MenuRepository
    {
        private readonly RandomMenuDbContext _db;
        public MenuRepository(RandomMenuDbContext db) => _db = db;

        public async Task<List<MenuItem>> GetRandomAsync(int count)
        {
            // Use SQL Server NEWID() for randomness
            return await _db.MenuItems
                .FromSqlInterpolated($"SELECT TOP({count}) * FROM MenuItems ORDER BY CHECKSUM(NEWID())")
                .ToListAsync();
        }

        public async Task<List<MenuItem>> GetAllAsync() => await _db.MenuItems.ToListAsync();
    }
}

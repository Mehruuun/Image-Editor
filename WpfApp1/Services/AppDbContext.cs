using System;
using Microsoft.EntityFrameworkCore;
using WpfApp1.Models;

namespace WpfApp1.Services
{
    internal class AppDbContext : DbContext
    {
        public DbSet<UserInfo> Users => Set<UserInfo>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connection = Environment.GetEnvironmentVariable("IMAGEEDITOR_DB")
                ?? throw new InvalidOperationException("Environment variable IMAGEEDITOR_DB is not set.");
            optionsBuilder.UseNpgsql(connection);
        }
    }
}

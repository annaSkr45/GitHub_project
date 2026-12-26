using Microsoft.EntityFrameworkCore;
using ProductManagement.API;
using ProductManagement.API.Data;
using ProductManagement.API.Models;

namespace ProductManagement.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
    : base(options) {}

    public DbSet<Product> Products => Set<Product>();
}
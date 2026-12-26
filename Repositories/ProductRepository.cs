using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using ProductManagement.API.Data;
using ProductManagement.API.DTOs;
using ProductManagement.API.Models;

namespace ProductManagement.API.Repositories;

public class ProductRepository(AppDbContext db, IMapper mapper) : IProductRepository
{
    public async Task<PagedResult<ProductReadDto>> GetPagedAsync(ProductQuery query)
    {
        IQueryable<Product> products = db.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
            products = products.Where(p => p.Name.Contains(query.Search));

        if (query.MinPrice.HasValue)
            products = products.Where(p => p.Price >= query.MinPrice.Value);

        if (query.MaxPrice.HasValue)
            products = products.Where(p => p.Price <= query.MaxPrice.Value);

        if (query.InStock == true)
            products = products.Where(p => p.Stock > 0);

        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 50);

        var totalCount = await products.CountAsync();

        var desc = string.Equals(query.SortDir, "desc",
            StringComparison.OrdinalIgnoreCase);

        var sorted = query.SortBy?.ToLower() switch
        {
            "name" => desc ? products.OrderByDescending(p => p.Name)
                            : products.OrderBy(p => p.Name),
            "price" => desc ? products.OrderByDescending(p => p.Price)
                            : products.OrderBy(p => p.Price),
            "stock" => desc ? products.OrderByDescending(p => p.Stock)
                            : products.OrderBy(p => p.Stock),
            _ => desc ? products.OrderByDescending(p => p.Id)
                            : products.OrderBy(p => p.Id)
        };

        var items = await sorted
            .ThenBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ProjectTo<ProductReadDto>(mapper.ConfigurationProvider)
            .ToListAsync();

        return new PagedResult<ProductReadDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<Product?> GetByIdAsync(int id)
        => await db.Products.FindAsync(id);

    public Task<bool> NameExistsAsync(string name, CancellationToken ct = default)
        => db.Products.AnyAsync(p => p.Name == name, ct);

    public void Add(Product product) => db.Products.Add(product);

    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
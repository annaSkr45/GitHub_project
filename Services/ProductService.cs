using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using ProductManagement.API.Data;
using ProductManagement.API.DTOs;
using ProductManagement.API.Models;

namespace ProductManagement.API.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _db;
    private readonly IMapper _mapper;

    private readonly IFileStorageService _files;

    public ProductService(AppDbContext db, IMapper mapper, IFileStorageService files)
    {
        _db = db;
        _mapper = mapper;
        _files = files;
    }

    public async Task<ProductReadDto?> GetByIdAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return null;
        return _mapper.Map<ProductReadDto>(product);
    }

    public async Task<ProductReadDto> CreateAsync(ProductCreateDto dto)
    {
        var product = _mapper.Map<Product>(dto);
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return _mapper.Map<ProductReadDto>(product);
    }

    public async Task<PagedResult<ProductReadDto>> GetPagedAsync(ProductQuery query)
    {
        IQueryable<Product> products = _db.Products.AsNoTracking();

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
            .ProjectTo<ProductReadDto>(_mapper.ConfigurationProvider)
            .ToListAsync();

        return new PagedResult<ProductReadDto>
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    // нове поле і параметр конструктора

    public async Task<string?> SetImageAsync(int id, IFormFile file)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return null;

        var oldFileName = product.ImageFileName;

        product.ImageFileName = await _files.SaveAsync(file);
        await _db.SaveChangesAsync();

        if (oldFileName is not null) _files.Delete(oldFileName);

        return product.ImageFileName;
    }


    public async Task<string?> GetImagePathAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product?.ImageFileName is null) return null;

        var path = _files.GetPath(product.ImageFileName);
        return File.Exists(path) ? path : null;
    }
}
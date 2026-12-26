using ProductManagement.API.DTOs;
using ProductManagement.API.Models;

namespace ProductManagement.API.Repositories;

public interface IProductRepository
{
    Task<PagedResult<ProductReadDto>> GetPagedAsync(ProductQuery query);
    Task<Product?> GetByIdAsync(int id);
    Task<bool> NameExistsAsync(string name, CancellationToken ct = default);
    void Add(Product product);
    Task SaveChangesAsync();
}
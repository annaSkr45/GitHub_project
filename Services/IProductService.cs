using ProductManagement.API.DTOs;
using ProductManagement.API.Models;

namespace ProductManagement.API.Services;

public interface IProductService
{
    Task<PagedResult<ProductReadDto>> GetPagedAsync(ProductQuery query);
    Task<ProductReadDto?> GetByIdAsync(int id);
    Task<ProductReadDto> CreateAsync(ProductCreateDto dto);

    Task<string?> SetImageAsync(int id, IFormFile file);
    Task<string?> GetImagePathAsync(int id);
}
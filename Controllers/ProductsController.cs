using Microsoft.AspNetCore.Mvc;
using ProductManagement.API.DTOs;
using ProductManagement.API.Services;
using FluentValidation;

namespace ProductManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;

    public ProductsController(IProductService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll(
    [FromQuery] ProductQuery query,
    [FromServices] IValidator<ProductQuery> validator)
    {
        var result = await validator.ValidateAsync(query);
        if (!result.IsValid)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            return ValidationProblem(ModelState);
        }
        return Ok(await _service.GetPagedAsync(query));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _service.GetByIdAsync(id);
        if (product is null) return NotFound("Product not found");
        return Ok(product);
    }

    // Завдання 2 · Завантаження фото
    [HttpPost("{id:int}/image")]
    public async Task<IActionResult> UploadImage(int id, IFormFile file)
    {
        var error = ImageValidator.Validate(file);
        if (error is not null) return BadRequest(error);

        var fileName = await _service.SetImageAsync(id, file);
        if (fileName is null) return NotFound("Product not found");

        return Ok(new { fileName });
    }

    [HttpGet("{id:int}/image")]
    public async Task<IActionResult> GetImage(int id)
    {
        var path = await _service.GetImagePathAsync(id);
        if (path is null) return NotFound("Image not found");

        var contentType = Path.GetExtension(path) == ".png"
            ? "image/png"
            : "image/jpeg";

        return PhysicalFile(path, contentType);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        ProductCreateDto dto,
        [FromServices] IValidator<ProductCreateDto> validator)
    {
        var result = await validator.ValidateAsync(dto);

        if (!result.IsValid)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

            return ValidationProblem(ModelState);
        }

        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet("boom")]
    public IActionResult Boom()
    => throw new InvalidOperationException("boom: secret details");

}
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using ProductManagement.API.Data;
using ProductManagement.API.DTOs;

namespace ProductManagement.API.Validators;

public class ProductCreateValidator : AbstractValidator<ProductCreateDto>
{
    public ProductCreateValidator(AppDbContext db)
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Price).GreaterThan(0);
        RuleFor(x => x.Stock).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CostPrice)
            .GreaterThanOrEqualTo(0)
            .LessThanOrEqualTo(x => x.Price);

        RuleFor(x => x.Name)
            .MustAsync(async (name, ct) =>
                !await db.Products.AnyAsync(p => p.Name == name, ct))
            .WithMessage("Product with this name already exists");
    }
}
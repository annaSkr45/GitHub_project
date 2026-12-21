using FluentValidation;
using ProductManagement.API.DTOs;

namespace ProductManagement.API.Validators;

public class ProductQueryValidator : AbstractValidator<ProductQuery>
{
    private static readonly string[] SortFields = ["name", "price", "stock"];
    private static readonly string[] SortDirections = ["asc", "desc"];

    public ProductQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 50);

        RuleFor(x => x.SortBy)
            .Must(s => SortFields.Contains(s!.ToLower()))
            .WithMessage("sortBy: name, price, stock")
            .When(x => x.SortBy is not null);

        RuleFor(x => x.SortDir)
            .Must(s => SortDirections.Contains(s!.ToLower()))
            .WithMessage("sortDir: asc, desc")
            .When(x => x.SortDir is not null);

        RuleFor(x => x.MaxPrice)
            .GreaterThanOrEqualTo(x => x.MinPrice)
            .When(x => x.MinPrice is not null && x.MaxPrice is not null);
    }
}
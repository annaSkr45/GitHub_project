namespace ProductManagement.API.DTOs;
public class ProductCreateDto
{
    public string? Name {get; set;}
    public decimal Price {get; set;}
    public decimal CostPrice {get; set;}
    public int Stock {get; set;}
}
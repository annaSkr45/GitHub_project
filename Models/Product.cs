using Microsoft.EntityFrameworkCore;
namespace ProductManagement.API.Models;
public class Product
{
    public int Id {get; set;}
    public string Name {get; set;} = "";
    [Precision(18, 2)]
    public decimal Price {get; set;}
    [Precision(18, 2)]
    public decimal CostPrice {get; set;}

    public int Stock {get; set;}

    public string? ImageFileName {get; set;}

}
namespace ProductManagement.API.DTOs;
public class ProductReadDto
{
    public int Id {get; set;}
    public string Name {get; set;} = "";
    public decimal Price {get; set;}
    public int Stock {get; set;}
    public string? ImageUrl { get; set; }
}
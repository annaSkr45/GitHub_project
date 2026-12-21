public class ProductQuery
{
    public int Page {get; set;} = 1;
    public int PageSize {get; set;} = 10;
    public string? SortBy {get; set;}
    public string? SortDir {get; set;}
    public string? Search {get; set;}
    public decimal? MinPrice {get; set;}
    public decimal? MaxPrice {get; set;}
    public bool? InStock {get; set;}
}
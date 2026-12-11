namespace FurnitureStore.Api.Models;

public class Product
{
    public int Id { get; set; }
    public string CategoryName { get; set; } = "";
    public string Title { get; set; } = "";
    public string Series { get; set; } = "";
    public string? QualityLevel { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public decimal? OldPrice { get; set; }
    public bool IsDelivery { get; set; }
    public decimal AvailableQty { get; set; }
    public int StoresCount { get; set; } = 99;
    public int CategoryId { get; set; }
    public double Rating { get; set; }

    // public ENUM  Badges { get; set; } 

}

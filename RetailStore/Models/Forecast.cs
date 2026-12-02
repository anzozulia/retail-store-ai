namespace RetailStore.Models;

public class Forecast
{
    public int ProductId { get; set; }

    public decimal AvgWeeklySales { get; set; }

    public int RecommendedOrder { get; set; }

    public DateTime CalculatedAt { get; set; }

    public virtual Product Product { get; set; } = null!;
}

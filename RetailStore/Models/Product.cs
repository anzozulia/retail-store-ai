using System.ComponentModel.DataAnnotations;

namespace RetailStore.Models;

public class Product
{
    public int ProductId { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = null!;

    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Range(0.01, 100000)]
    public decimal Price { get; set; }

    [Display(Name = "Stock")]
    [Range(0, 100000)]
    public int StockQuantity { get; set; }

    [Display(Name = "Min stock")]
    [Range(0, 1000)]
    public int MinStock { get; set; }

    public virtual Category? Category { get; set; }

    public virtual Forecast? Forecast { get; set; }

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
}

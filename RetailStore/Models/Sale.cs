using System.ComponentModel.DataAnnotations;

namespace RetailStore.Models;

public class Sale
{
    public int SaleId { get; set; }

    [Display(Name = "Product")]
    public int ProductId { get; set; }

    [Display(Name = "Customer")]
    public int? CustomerId { get; set; }

    [Range(1, 1000)]
    public int Quantity { get; set; }

    public decimal Price { get; set; }

    [Display(Name = "Date")]
    public DateTime SaleDate { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual Product? Product { get; set; }
}

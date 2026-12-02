using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RetailStore.Models;

namespace RetailStore.Controllers;

public class HomeController : Controller
{
    private readonly RetailStoreContext _context;

    public HomeController(RetailStoreContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var fromDate = DateTime.Today.AddDays(-30);
        var sales = await _context.Sales
            .Include(s => s.Product)
            .Where(s => s.SaleDate >= fromDate)
            .ToListAsync();

        ViewBag.ProductCount = await _context.Products.CountAsync();
        ViewBag.LowStockCount = await _context.Products.CountAsync(p => p.StockQuantity < p.MinStock);
        ViewBag.SalesCount = sales.Count;
        ViewBag.Revenue = sales.Sum(s => s.Quantity * s.Price);

        var days = sales
            .GroupBy(s => s.SaleDate.Date)
            .OrderBy(g => g.Key)
            .ToList();
        ViewBag.DayLabels = days.Select(g => g.Key.ToString("dd.MM")).ToList();
        ViewBag.DayRevenue = days.Select(g => g.Sum(s => s.Quantity * s.Price)).ToList();

        var topProducts = sales
            .GroupBy(s => s.Product!.Name)
            .Select(g => new { Name = g.Key, Quantity = g.Sum(s => s.Quantity) })
            .OrderByDescending(x => x.Quantity)
            .Take(5)
            .ToList();
        ViewBag.TopNames = topProducts.Select(x => x.Name).ToList();
        ViewBag.TopQuantities = topProducts.Select(x => x.Quantity).ToList();

        return View();
    }
}

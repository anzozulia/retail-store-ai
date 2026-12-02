using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RetailStore.Models;

namespace RetailStore.Controllers;

public class ForecastController : Controller
{
    private readonly RetailStoreContext _context;

    public ForecastController(RetailStoreContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var forecasts = await _context.Forecasts
            .Include(f => f.Product)
            .OrderByDescending(f => f.RecommendedOrder)
            .ThenBy(f => f.ProductId)
            .ToListAsync();

        return View(forecasts);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Recalculate()
    {
        await _context.Database.ExecuteSqlRawAsync("EXEC usp_CalculateForecast");
        TempData["Message"] = "Forecast recalculated.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restock(int productId, int quantity)
    {
        await _context.Database.ExecuteSqlAsync($"EXEC usp_RestockProduct {productId}, {quantity}");
        await _context.Database.ExecuteSqlRawAsync("EXEC usp_CalculateForecast");
        TempData["Message"] = "Stock updated and forecast recalculated.";
        return RedirectToAction(nameof(Index));
    }
}

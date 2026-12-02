using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RetailStore.Models;

namespace RetailStore.Controllers;

public class SalesController : Controller
{
    private readonly RetailStoreContext _context;

    public SalesController(RetailStoreContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var sales = await _context.Sales
            .Include(s => s.Product)
            .Include(s => s.Customer)
            .OrderByDescending(s => s.SaleDate)
            .Take(50)
            .ToListAsync();

        return View(sales);
    }

    public IActionResult Create()
    {
        LoadLists(null);
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ProductId,CustomerId,Quantity")] Sale sale)
    {
        if (ModelState.IsValid)
        {
            var product = await _context.Products.FindAsync(sale.ProductId);
            if (product == null)
            {
                return NotFound();
            }

            sale.Price = product.Price;

            try
            {
                _context.Sales.Add(sale);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Sale saved.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                ModelState.AddModelError("", ex.InnerException?.Message ?? ex.Message);
            }
        }

        LoadLists(sale);
        return View(sale);
    }

    private void LoadLists(Sale? sale)
    {
        var products = _context.Products
            .OrderBy(p => p.ProductId)
            .Select(p => new { p.ProductId, Text = p.Name + " (in stock: " + p.StockQuantity + ")" });

        ViewBag.ProductId = new SelectList(products, "ProductId", "Text", sale?.ProductId);
        ViewBag.CustomerId = new SelectList(_context.Customers.OrderBy(c => c.CustomerId), "CustomerId", "Name", sale?.CustomerId);
    }
}

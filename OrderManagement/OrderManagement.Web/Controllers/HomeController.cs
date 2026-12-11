using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Web.Data;
using OrderManagement.Web.Models;
using OrderManagement.Web.ViewModels;
namespace OrderManagement.Web.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController (AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var productCount = await _db.Products.CountAsync();
        var orderCount = await _db.Orders.CountAsync();
        var lowStockCount = await _db.Products.CountAsync(p => p.Stock < 10);
        var totals = await _db.Orders
            .Where(o => o.Status != OrderStatus.Cancelled)
            .Select(o => o.Total)
            .ToListAsync();
        var revenue = totals.Sum();
        var recent = await _db.Orders
            .OrderByDescending(o => o.Id)
            .Take(5)
            .ToListAsync();

        var model = new DashboardViewModel(productCount, orderCount, revenue, lowStockCount, recent);
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        var requestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
        return View(new ErrorViewModel(requestId));
    }
}

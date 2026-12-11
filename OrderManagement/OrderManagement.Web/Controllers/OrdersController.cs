using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderManagement.Web.ViewModels;
using OrderManagement.Web.Data;
using OrderManagement.Web.Models;

namespace OrderManagement.Web.Controllers;

public class OrdersController : Controller
{
    private readonly AppDbContext _db;

    public OrdersController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(OrderStatus? status)
    {
        IQueryable<Order> query = _db.Orders;

        if (status.HasValue)
        {
            query = query.Where(o => o.Status == status.Value);
        }

        var orders = await query
            .OrderByDescending(o => o.Id)
            .ToListAsync();

        ViewBag.ActiveStatus = status;
        return View(orders);
    }

    public async Task<IActionResult> Details(int id)
    {
        var order = await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null)
        {
            return NotFound();
        }

        ViewBag.NextSteps = NextSteps(order.Status);

        return View(order);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new CreateOrderViewModel();
        await FillProductLinesAsync(model);

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateOrderViewModel model)
    {
        var chosen = model.Lines.Where(l => l.Quantity > 0).ToList();

        if (chosen.Count == 0)
        {
            ModelState.AddModelError(string.Empty,
                "Choose at least one product (quantity 1 or more).");
        }

        if (!ModelState.IsValid)
        {
            await FillProductLinesAsync(model);
            return View(model);
        }

        var ids = chosen.Select(l => l.ProductId).ToList();

        var products = await _db.Products
            .Where(p => ids.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id);

        var order = new Order
        {
            CustomerId = model.CustomerId
        };

        foreach (var line in chosen)
        {
            if (!products.TryGetValue(line.ProductId, out var product))
            {
                ModelState.AddModelError(string.Empty,
                    $"Product {line.ProductId} no longer exists.");
                continue;
            }

            if (product.Stock < line.Quantity)
            {
                ModelState.AddModelError(string.Empty,
                    $"Only {product.Stock} '{product.Name}' left in stock.");
                continue;
            }

            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                UnitPrice = product.Price,
                Quantity = line.Quantity
            });

            order.Total += product.Price * line.Quantity;
            product.Stock -= line.Quantity;
        }

        if (!ModelState.IsValid)
        {
            await FillProductLinesAsync(model);
            return View(model);
        }

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        TempData["Success"] =
            $"Order #{order.Id} placed. Total ₹{order.Total:N2}.";

        return RedirectToAction(nameof(Details),
            new { id = order.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(
        int id,
        OrderStatus newStatus)
    {
        var order = await _db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order is null)
        {
            return NotFound();
        }

        if (!NextSteps(order.Status).Contains(newStatus))
        {
            TempData["Error"] =
                $"Order #{order.Id} cannot move from {order.Status} to {newStatus}.";

            return RedirectToAction(nameof(Details),
                new { id });
        }

        if (newStatus == OrderStatus.Cancelled)
        {
            foreach (var item in order.Items)
            {
                var product = await _db.Products.FindAsync(item.ProductId);

                if (product is not null)
                {
                    product.Stock += item.Quantity;
                }
            }
        }

        order.Status = newStatus;

        await _db.SaveChangesAsync();

        TempData["Success"] =
            $"Order #{order.Id} is now {newStatus}.";

        return RedirectToAction(nameof(Details),
            new { id });
    }

    private static List<OrderStatus> NextSteps(OrderStatus current)
        => current switch
        {
            OrderStatus.Pending =>
                [OrderStatus.Paid, OrderStatus.Cancelled],

            OrderStatus.Paid =>
                [OrderStatus.Shipped, OrderStatus.Cancelled],

            OrderStatus.Shipped =>
                [OrderStatus.Delivered],

            _ => []
        };

    private async Task FillProductLinesAsync(CreateOrderViewModel model)
    {
        var products = await _db.Products
            .AsNoTracking()
            .OrderBy(p => p.Name)
            .ToListAsync();

        var typed = model.Lines
            .GroupBy(l => l.ProductId)
            .ToDictionary(g => g.Key, g => g.First().Quantity);

        model.Lines = products.Select(p => new OrderLineInput
        {
            ProductId = p.Id,
            ProductName = p.Name,
            Price = p.Price,
            Stock = p.Stock,
            Quantity = typed.GetValueOrDefault(p.Id)
        }).ToList();
    }
}
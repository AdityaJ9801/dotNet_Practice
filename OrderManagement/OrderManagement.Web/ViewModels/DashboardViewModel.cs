using OrderManagement.Web.Models;
namespace OrderManagement.Web.ViewModels;
public record DashboardViewModel(
            int ProductCount,
    int OrderCount,
    decimal Revenue,                 
    int LowStockCount,              
    List<Order> RecentOrders);
public record ErrorViewModel(string? RequestId);





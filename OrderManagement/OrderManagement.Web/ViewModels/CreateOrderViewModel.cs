using System.ComponentModel.DataAnnotations;

namespace OrderManagement.Web.ViewModels;

public class CreateOrderViewModel
{
    [Range(1, int.MaxValue, ErrorMessage = "Customer number must be 1 or more.")]
    [Display(Name = "Customer number")]
    public int CustomerId { get; set; } = 1;

    public List<OrderLineInput> Lines { get; set; } = new();
}

public class OrderLineInput
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Stock { get; set; }

    [Range(0, 100, ErrorMessage = "Quantity must be 0 to 100.")]
    public int Quantity { get; set; }
}
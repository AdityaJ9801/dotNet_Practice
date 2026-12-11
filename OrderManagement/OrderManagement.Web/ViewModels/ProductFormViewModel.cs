using System.ComponentModel.DataAnnotations;

namespace OrderManagement.Web.ViewModels;

public class ProductFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter a product name.")]
    [StringLength(100, MinimumLength = 2,
        ErrorMessage = "Name must be 2 to 100 characters.")]
    [Display(Name = "Product name")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 1_000_000,
        ErrorMessage = "Price must be between 1 and 10,00,000.")]
    [Display(Name = "Price (₹)")]
    public decimal Price { get; set; }

    [Range(0, 10_000,
        ErrorMessage = "Stock must be between 0 and 10,000.")]
    [Display(Name = "Units in stock")]
    public int Stock { get; set; }

    public bool IsNew => Id == 0;
}
using System;
using System.Collections.Generic;

class Product
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public double Price { get; set; }
    public int AvailableStock { get; set; }
}

class CartItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }

    public double TotalPrice
    {
        get { return Price * Quantity; }
    }
}

class Program
{
    static List<Product> products = new List<Product>()
    {
        new Product { ProductId = 101, ProductName = "Laptop", Price = 55000, AvailableStock = 10 },
        new Product { ProductId = 102, ProductName = "Mouse", Price = 500, AvailableStock = 25 },
        new Product { ProductId = 103, ProductName = "Keyboard", Price = 1200, AvailableStock = 15 },
        new Product { ProductId = 104, ProductName = "Monitor", Price = 12000, AvailableStock = 8 },
        new Product { ProductId = 105, ProductName = "Headphones", Price = 2000, AvailableStock = 20 }
    };

    static List<CartItem> cart = new List<CartItem>();

    static void Main(string[] args)
    {
        int choice;

        do
        {
            Console.WriteLine("\n=================================");
            Console.WriteLine(" ONLINE SHOPPING CART");
            Console.WriteLine("=================================");
            Console.WriteLine("1. Display Available Products");
            Console.WriteLine("2. Add Product to Cart");
            Console.WriteLine("3. View Shopping Cart");
            Console.WriteLine("4. Update Product Quantity");
            Console.WriteLine("5. Remove Product from Cart");
            Console.WriteLine("6. Search Product");
            Console.WriteLine("7. Generate Final Bill");
            Console.WriteLine("8. Exit");

            Console.Write("\nEnter Your Choice : ");
            choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    DisplayProducts();
                    break;

                case 2:
                    AddProductToCart();
                    break;

                case 3:
                    ViewCart();
                    break;

                case 4:
                    UpdateQuantity();
                    break;

                case 5:
                    RemoveProduct();
                    break;

                case 6:
                    SearchProduct();
                    break;

                case 7:
                    GenerateBill();
                    break;

                case 8:
                    Console.WriteLine("\nThank you for visiting our shopping application!");
                    break;

                default:
                    Console.WriteLine("\nInvalid Choice!");
                    break;
            }

        } while (choice != 8);
    }

    static void DisplayProducts()
    {
        Console.WriteLine("\n========== AVAILABLE PRODUCTS ==========");

        Console.WriteLine("ID\tProduct\t\tPrice\tStock");

        foreach (Product p in products)
        {
            Console.WriteLine(
                $"{p.ProductId}\t{p.ProductName}\t\t{p.Price}\t{p.AvailableStock}");
        }
    }

    static void AddProductToCart()
    {
        Console.Write("\nEnter Product ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Product product = products.Find(p => p.ProductId == id);

        if (product == null)
        {
            Console.WriteLine("Product Not Found!");
            return;
        }

        Console.Write("Enter Quantity: ");
        int qty = Convert.ToInt32(Console.ReadLine());

        if (qty > product.AvailableStock)
        {
            Console.WriteLine("Insufficient Stock!");
            return;
        }

        CartItem item = cart.Find(c => c.ProductId == id);

        if (item != null)
        {
            item.Quantity += qty;
        }
        else
        {
            cart.Add(new CartItem
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Price = product.Price,
                Quantity = qty
            });
        }

        product.AvailableStock -= qty;

        Console.WriteLine($"{product.ProductName} added to shopping cart successfully!");
    }

    static void ViewCart()
    {
        if (cart.Count == 0)
        {
            Console.WriteLine("\nYour shopping cart is empty!");
            return;
        }

        double grandTotal = 0;

        Console.WriteLine("\n========== MY SHOPPING CART ==========");
        Console.WriteLine("ID\tProduct\t\tPrice\tQty\tTotal");

        foreach (CartItem item in cart)
        {
            Console.WriteLine(
                $"{item.ProductId}\t{item.ProductName}\t\t{item.Price}\t{item.Quantity}\t{item.TotalPrice}");

            grandTotal += item.TotalPrice;
        }

        Console.WriteLine("--------------------------------------");
        Console.WriteLine($"Grand Total : Rs. {grandTotal}");
    }

    static void UpdateQuantity()
    {
        Console.Write("\nEnter Product ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        CartItem item = cart.Find(c => c.ProductId == id);

        if (item == null)
        {
            Console.WriteLine("Product not found in cart!");
            return;
        }

        Console.Write("Enter New Quantity: ");
        int newQty = Convert.ToInt32(Console.ReadLine());

        if (newQty == 0)
        {
            Console.WriteLine("Use Remove Product option.");
            return;
        }

        Product product = products.Find(p => p.ProductId == id);

        int oldQty = item.Quantity;

        if ((product.AvailableStock + oldQty) < newQty)
        {
            Console.WriteLine("Insufficient stock available!");
            return;
        }

        product.AvailableStock += oldQty;
        product.AvailableStock -= newQty;

        item.Quantity = newQty;

        Console.WriteLine("Cart quantity updated successfully!");
    }

    static void RemoveProduct()
    {
        Console.Write("\nEnter Product ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        CartItem item = cart.Find(c => c.ProductId == id);

        if (item == null)
        {
            Console.WriteLine("Product not found in cart!");
            return;
        }

        Product product = products.Find(p => p.ProductId == id);

        product.AvailableStock += item.Quantity;

        cart.Remove(item);

        Console.WriteLine($"{item.ProductName} removed from shopping cart successfully!");
    }

    static void SearchProduct()
    {
        Console.WriteLine("\nSearch By:");
        Console.WriteLine("1. Product ID");
        Console.WriteLine("2. Product Name");

        int option = Convert.ToInt32(Console.ReadLine());

        if (option == 1)
        {
            Console.Write("Enter Product ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Product product = products.Find(p => p.ProductId == id);

            if (product != null)
            {
                Console.WriteLine("\nProduct Found!");
                Console.WriteLine($"Product ID: {product.ProductId}");
                Console.WriteLine($"Product Name: {product.ProductName}");
                Console.WriteLine($"Price: {product.Price}");
                Console.WriteLine($"Available Stock: {product.AvailableStock}");
            }
            else
            {
                Console.WriteLine("Product Not Found!");
            }
        }
        else if (option == 2)
        {
            Console.Write("Enter Product Name: ");
            string name = Console.ReadLine();

            Product product = products.Find(
                p => p.ProductName.Equals(
                    name,
                    StringComparison.OrdinalIgnoreCase));

            if (product != null)
            {
                Console.WriteLine("\nProduct Found!");
                Console.WriteLine($"Product ID: {product.ProductId}");
                Console.WriteLine($"Product Name: {product.ProductName}");
                Console.WriteLine($"Price: {product.Price}");
                Console.WriteLine($"Available Stock: {product.AvailableStock}");
            }
            else
            {
                Console.WriteLine("Product Not Found!");
            }
        }
    }

    static void GenerateBill()
    {
        if (cart.Count == 0)
        {
            Console.WriteLine("Cart is Empty!");
            return;
        }

        double grandTotal = 0;

        Console.WriteLine("\n========== FINAL INVOICE ==========");
        Console.WriteLine("Product\t\tPrice\tQty\tTotal");

        foreach (CartItem item in cart)
        {
            Console.WriteLine(
                $"{item.ProductName}\t\t{item.Price}\t{item.Quantity}\t{item.TotalPrice}");

            grandTotal += item.TotalPrice;
        }

        double discountPercent = 0;

        if (grandTotal < 5000)
            discountPercent = 0;
        else if (grandTotal < 10000)
            discountPercent = 5;
        else if (grandTotal < 50000)
            discountPercent = 10;
        else
            discountPercent = 15;

        double discount = grandTotal * discountPercent / 100;
        double finalAmount = grandTotal - discount;

        Console.WriteLine("-----------------------------------");
        Console.WriteLine($"Grand Total : {grandTotal}");
        Console.WriteLine($"Discount ({discountPercent}%) : {discount}");
        Console.WriteLine("-----------------------------------");
        Console.WriteLine($"Final Payable Amount : {finalAmount}");
        Console.WriteLine("\nThank you for shopping!");

        cart.Clear();
    }
}
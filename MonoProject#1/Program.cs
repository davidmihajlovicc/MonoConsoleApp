using MonoProject_1;
using System.Drawing;
using System.Runtime.ConstrainedExecution;

Console.WriteLine("Welcome to online shop!");
Console.WriteLine("Enter your name:");


string name = Console.ReadLine();
Console.WriteLine("Enter your balance:");
decimal balance = decimal.Parse(Console.ReadLine());

Console.WriteLine("Choose your role (1 for User, 2 for Admin):");
int roleChoice = int.Parse(Console.ReadLine());

List<Product> products = new List<Product>
{
    new Clothing(1 ,"T-Shirt", 20, 100, "M", "Red"),
    new Clothing(2, "Jeans", 50, 50, "L", "Blue"),
    new Electronics(15, "Smartphone", 500, 30, 2),
    new Electronics(16, "Laptop", 1000, 20, 3)
};

User user = new Admin(name, balance, products, roleChoice == 1 ? Role.User : Role.Admin);
Console.WriteLine();
Console.WriteLine("Hello! " + user.DisplayInfo()+ "\n");

static void DisplayProducts(List<Product> products)
{
    Console.WriteLine("Available products:\n");
    foreach (var product in products)
    {
        Console.WriteLine(product.DisplayInfo());
    }
}

static void AddToCart(List<Product> products, User user) {
    Console.WriteLine("\nEnter the product ID to add to cart:");

    int id = int.Parse(Console.ReadLine());

    Product product = products.FirstOrDefault(p => p.Id == id);

    if (product == null)
    {
        Console.WriteLine("Product not found!");
    }
    else
    {
        Console.WriteLine("Enter Quantity:");
        user.AddToCart(product, int.Parse(Console.ReadLine()));
    }
}



bool isRunning = true;

while (isRunning) {

    Console.WriteLine(user.DisplayInfo() + "\n");
    if (user.Role == Role.User)
    {
        Console.WriteLine("\n--- USER MENU ---");
        Console.WriteLine("1. View products");
        Console.WriteLine("2. Add to cart");
        Console.WriteLine("3. View cart");
        Console.WriteLine("4. Checkout");
        Console.WriteLine("0. Logout");

        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                {
                    DisplayProducts(products);
                    break;
                }

            case "2":
                { 
                    AddToCart(products, user);
                    break;
                }

            case "3":
                {
                    Console.WriteLine(user.ShoopingCart.DisplayInfo());
                    break;
                }

            case "4":
                {
                    user.Checkout();
                    break;
                }

            case "0":
                isRunning = false;
                break;

            default:
                Console.WriteLine("Invalid option");
                break;
        }

    }
    else if (user.Role == Role.User || user.Role == Role.Admin)
    {

        Admin admin = (Admin)user;
        Console.WriteLine("\n--- ADMIN MENU ---");
        Console.WriteLine("1. View products");
        Console.WriteLine("2. Add to cart");
        Console.WriteLine("3. Checkout");
        Console.WriteLine("4. Add product");
        Console.WriteLine("5. Delete product");
        Console.WriteLine("6. Set discount");
        Console.WriteLine("0. Logout");

        string choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                {
                    DisplayProducts(products);
                    break;
                }

            case "2":
                {
                    AddToCart(products, user);
                    break;
                }

            case "3":
                {
                    user.Checkout();
                    break;
                }

            case "4":
                {
                    Console.WriteLine("If you want to add Clothing type 1, if you want to add Electronics type 2");
                    int productChoice = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter product ID:");
                    int productId = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter product name:");
                    string productName = Console.ReadLine();
                    Console.WriteLine("Enter product price:");
                    decimal productPrice = decimal.Parse(Console.ReadLine());
                    Console.WriteLine("Enter stock quantity:");
                    int productQuantity = int.Parse(Console.ReadLine());
                    if (productChoice == 1)
                    {
                        Console.WriteLine("Enter size:");
                        string size = Console.ReadLine();
                        Console.WriteLine("Enter color:");
                        string color = Console.ReadLine();
                        admin.AddProduct(new Clothing(productId, productName, productPrice, productQuantity, size, color));
                    }
                    else if (productChoice == 2)
                    {
                        Console.WriteLine("Enter warranty years:");
                        int warrantyYears = int.Parse(Console.ReadLine());
                        admin.AddProduct(new Electronics(productId, productName, productPrice, productQuantity, warrantyYears));
                    }

                    break;
                }

            case "5":
                {
                    Console.WriteLine("Enter product ID to delete:");
                    int id = int.Parse(Console.ReadLine());
                    Product product = products.FirstOrDefault(p => p.Id == id);
                    if (product != null)
                    {
                        admin.RemoveProduct(product);
                        Console.WriteLine("Product deleted.");
                    }
                    else
                    {
                        Console.WriteLine("Product not found!");
                    }
                    break;
                }
                

            case "6":
                {
                    Console.WriteLine("Choose 1 for Percentage discount or 2 for Fixed amount discount:");
                    int discountChoice = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter product ID:");
                    int productId = int.Parse(Console.ReadLine());
                    Product product = products.FirstOrDefault(p => p.Id == productId);
                    if (product != null)
                    {
                        if (discountChoice == 1)
                        {
                            Console.WriteLine("Enter discount percentage:");
                            int discountPercentage = int.Parse(Console.ReadLine());
                            admin.SetDiscount(product, new PercentageDiscount(discountPercentage));
                        }
                        else if (discountChoice == 2)
                        {
                            Console.WriteLine("Enter discount amount:");
                            decimal discountAmount = decimal.Parse(Console.ReadLine());
                            admin.SetDiscount(product, new FixedAmountDiscount(discountAmount));
                
                        }
                    }
                    else
                    {
                        Console.WriteLine("Product not found!");
                    }
                    break;
                }
             
                

            case "0":
                isRunning = false;
                break;

            default:
                Console.WriteLine("Invalid option");
                break;
        }


    }

}







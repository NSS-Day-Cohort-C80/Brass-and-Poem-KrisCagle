
//create a "products" variable here to include at least five Product instances. Give them appropriate ProductTypeIds.

List <Product> products = new List<Product>()
{
    new Product
    {
        Name = "Trumpets Are Nice And Why You Need One",
        Price = 19.99M,
        ProductTypeId = 2
    },
    new Product
    {
        Name = "Trombone",
        Price = 459.99M,
        ProductTypeId = 1
    },
    new Product
    {
        Name = "Band Kids Aren't Nerds - an Autobiography",
        Price = 35.00M,
        ProductTypeId = 2
    },
    new Product
    {
        Name = "Trumpet",
        Price = 560.99M,
        ProductTypeId = 1
    },
    new Product
    {
        Name = "French Horn",
        Price = 600.00M,
        ProductTypeId = 1
    },
    new Product
    {
        Name = "How to Play Music",
        Price = 45.99M,
        ProductTypeId = 2
    },
};
//create a "productTypes" variable here with a List of ProductTypes, and add "Brass" and "Poem" types to the List. 
List <ProductType> productTypes = new List <ProductType>()
{
    new ProductType()
    {
        Title = "Brass",
        Id = 1
    },
    
    new ProductType()
    {
        Title = "Book",
        Id = 2
    }
};
//put your greeting here
Console.WriteLine("Welcome to Brass and Poem");
//implement your loop here
string choice = null;
while (choice != "5")
{
    DisplayMenu();
    choice = Console.ReadLine();

    if (choice == "1")
    {
    DisplayAllProducts(products, productTypes);
    }
    else if (choice == "2")
    {
    DeleteProduct(products, productTypes);
    }
    else if (choice == "3")
    {
    AddProduct(products, productTypes);
    }
    else if (choice == "4")
    {
        UpdateProduct(products, productTypes);
    }
}
void DisplayMenu()
{
    Console.WriteLine("1. Display all products");
    Console.WriteLine("2. Delete a product");
    Console.WriteLine("3. Add a new product");
    Console.WriteLine("4. Update product properties");
    Console.WriteLine("5. Exit");
}

void DisplayAllProducts(List<Product> products, List<ProductType> productTypes)
{
    Console.WriteLine("All Products");
    int index = 1;
    
    foreach (Product p in products)
    {
        ProductType type = null;
        
        foreach (ProductType pt in productTypes)
        {
            if (pt.Id == p.ProductTypeId)
            {
                type = pt;
                break;
            }
        }
        
        Console.WriteLine($"{index}. {p.Name} - ${p.Price} ({type.Title})");
        index++;
    }
}

void DeleteProduct(List<Product> products, List<ProductType> productTypes)
{
    DisplayAllProducts(products, productTypes);
    
    Console.WriteLine("Enter the Number of The Product You Want to Delete:");
    string input = Console.ReadLine();
    
    if (string.IsNullOrEmpty(input) || !int.TryParse(input.Trim(), out int response))
    {
        return;
    }
    
    if (response < 1 || response > products.Count)
    {
        return;
    }
    
    Product chosenProduct = products[response - 1];
    
    Console.WriteLine($"Are you sure you want to delete {chosenProduct.Name}? (y/n)");
    string confirm = Console.ReadLine();
    
    // If no confirmation input is provided, default to "y"
    if (string.IsNullOrEmpty(confirm))
    {
        confirm = "y";
    }
    
    confirm = confirm.Trim().ToLower();
    if (confirm == "y")
    {
        products.Remove(chosenProduct);
        Console.WriteLine($"{chosenProduct.Name} has been removed from inventory.");
    }
}

void AddProduct(List<Product> products, List<ProductType> productTypes)
{
    Console.WriteLine("Enter the Product Name: ");
    string name = Console.ReadLine();
    Console.WriteLine("Enter the Price: ");
    decimal price = decimal.Parse(Console.ReadLine());
    
    Console.WriteLine("\nPoem or Brass?: ");
    Console.WriteLine(string.Join("\n", productTypes.Select((pt, i) =>
        $"{i + 1}. {pt.Title}")));
    
    string typeChoice = Console.ReadLine();
    ProductType productType = productTypes[int.Parse(typeChoice) - 1];
    
    int newId = products.Count > 0 ? products.Max(p => p.ProductTypeId) + 1 : 1;
    
    products.Add(new Product()
    {
        Name = name,
        Price = price,
        ProductTypeId = productType.Id
    });
    
    Console.WriteLine("Product added successfully!");
}

    // throw new NotImplementedException();


void UpdateProduct(List<Product> products, List<ProductType> productTypes)
{
    DisplayAllProducts( products, productTypes);
    Product chosenProduct = null;
    
    while (chosenProduct == null)
    {
        Console.Write("Enter the number of the product you want to update: ");
        int response = int.Parse(Console.ReadLine().Trim());
        chosenProduct = products[response - 1];
    }

    Console.WriteLine($"Now Editing {chosenProduct.Name}");
    
    Console.WriteLine($"Enter a new name (Current Name: {chosenProduct.Name}):");
    string newName = Console.ReadLine();
    chosenProduct.Name = newName;

    Console.WriteLine($"Enter a new price (Current Price: ${chosenProduct.Price}):");
    string priceInput = Console.ReadLine();
    if (!string.IsNullOrEmpty(priceInput))
    {
    decimal newPrice = decimal.Parse(priceInput);
    chosenProduct.Price = newPrice;
    }
    
    Console.WriteLine(" Is the Product a Poem or Brass?");
    Console.WriteLine("1. Poem");
    Console.WriteLine("2. Brass");
    
    string typeChoice = Console.ReadLine();
    if (!string.IsNullOrEmpty(typeChoice))
    {
    ProductType newType = productTypes[int.Parse(typeChoice)- 1];
    chosenProduct.ProductTypeId = newType.Id;
    }

    Console.WriteLine("Product updated successfully!");

    //throw new NotImplementedException();
}

// // don't move or change this!
 public partial class Program { }
using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static List<LibraryItem> catalog = new List<LibraryItem>();
    static List<CheckoutItem> checkoutList = new List<CheckoutItem>();

    static void Main()
    {
        LoadCatalog();
        MainMenu();
    }

    // ========================= MENU LOOP =========================
    static void MainMenu()
    {
        int choice = 0;

        while (choice != 8)
        {
            Console.WriteLine("\n===== Campus Library Checkout System =====");
            Console.WriteLine("1. Add a library item");
            Console.WriteLine("2. View available items");
            Console.WriteLine("3. Check out an item");
            Console.WriteLine("4. Return an item");
            Console.WriteLine("5. View my checkout receipt");
            Console.WriteLine("6. Save my checkout list");
            Console.WriteLine("7. Load my checkout list");
            Console.WriteLine("8. Exit");

            Console.Write("Select an option: ");
            int.TryParse(Console.ReadLine(), out choice);

            Console.WriteLine();

            switch (choice)
            {
                case 1: AddItem(); break;
                case 2: ViewCatalog(); break;
                case 3: CheckoutItem(); break;
                case 4: ReturnItem(); break;
                case 5: ViewReceipt(); break;
                case 6: SaveCheckoutList(); break;
                case 7: LoadCheckoutList(); break;
                case 8: Console.WriteLine("Goodbye!"); break;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    // ========================= CATALOG LOAD =========================
    static void LoadCatalog()
    {
        if (!File.Exists("catalog.txt"))
        {
            Console.WriteLine("catalog.txt missing. Creating an empty catalog...");
            File.WriteAllText("catalog.txt", "");
        }

        string[] lines = File.ReadAllLines("catalog.txt");
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            var parts = line.Split(',');
            catalog.Add(new LibraryItem(
                int.Parse(parts[0]),
                parts[1],
                parts[2],
                double.Parse(parts[3])
            ));
        }
    }

    // ========================= MENU FUNCTIONS =========================
static void AddItem()
{
    // ID
    int id;
    while (true)
    {
        Console.Write("Enter ID: ");
        var input = Console.ReadLine();
        if (input != null && int.TryParse(input.Trim(), out id)) break;
        Console.WriteLine("Invalid ID. Enter a whole number.");
    }

    // Title
    string title;
    while (true)
    {
        Console.Write("Enter Title: ");
        title = Console.ReadLine() ?? "";
        if (!string.IsNullOrWhiteSpace(title)) break;
        Console.WriteLine("Title cannot be empty.");
    }

    // Type
    string type;
    while (true)
    {
        Console.Write("Enter Type (Book/DVD): ");
        var typeInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(typeInput))
        {
            type = typeInput;
            break;
        }
        Console.WriteLine("Type cannot be empty.");
    }

    // Daily Late Fee (use invariant culture for consistent file format)
    double fee;
    while (true)
    {
        Console.Write("Enter Daily Late Fee: ");
        var input = Console.ReadLine();
        if (input != null && double.TryParse(input.Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out fee)) break;
        Console.WriteLine("Invalid fee. Use numeric format (e.g. 1.50).");
    }

    var item = new LibraryItem(id, title, type, fee);
    catalog.Add(item);

    File.AppendAllText("catalog.txt", $"{id},{title},{type},{fee.ToString(System.Globalization.CultureInfo.InvariantCulture)}{Environment.NewLine}");

    Console.WriteLine("Item added.");
}
    static void ViewCatalog()
    {
        Console.WriteLine("===== Catalog Items =====");
        foreach (var item in catalog)
            Console.WriteLine(item);
    }

    static void CheckoutItem()
    {
        Console.Write("Enter ID to check out: ");
        int id;
        var input = Console.ReadLine();
        if (input == null || !int.TryParse(input.Trim(), out id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        var item = catalog.Find(x => x.Id == id);
        if (item == null)
        {
            Console.WriteLine("Item not found.");
            return;
        }

        // Check if already checked out
        if (checkoutList.Exists(c => c.Item.Id == id))
        {
            Console.WriteLine("Item already checked out.");
            return;
        }

        int loanDays = (item.Type == "DVD") ? 3 : 7;
        var dueDate = DateTime.Now.AddDays(loanDays);

        checkoutList.Add(new CheckoutItem(item, dueDate));

        Console.WriteLine($"{item.Title} checked out. Due: {dueDate:yyyy-MM-dd}");
    }

    static void ReturnItem()
    {
        Console.Write("Enter ID to return: ");
        string input = Console.ReadLine() ?? "";
        int id;
        if (input == null || !int.TryParse(input.Trim(), out id))
        {
            Console.WriteLine("Invalid ID.");
            return;
        }

        var checkoutItem = checkoutList.Find(c => c.Item.Id == id);

        if (checkoutItem == null)
        {
            Console.WriteLine("Item not in checkout list.");
            return;
        }

        checkoutList.Remove(checkoutItem);
        Console.WriteLine("Item returned.");
    }

    static void SaveCheckoutList()
    {
        using (StreamWriter sw = new StreamWriter("myCheckouts.txt"))
        {
            foreach (var item in checkoutList)
                sw.WriteLine(item.ToString());
        }

        Console.WriteLine("Checkout list saved.");
    }

    static void LoadCheckoutList()
    {
        if (!File.Exists("myCheckouts.txt"))
        {
            Console.WriteLine("No saved checkout list found.");
            return;
        }

        checkoutList.Clear();

        foreach (string line in File.ReadAllLines("myCheckouts.txt"))
        {
            var parts = line.Split(',');

            // Find the matching item in catalog
            var item = catalog.Find(x => x.Id == int.Parse(parts[0]));
            if (item != null)
            {
                var due = DateTime.Parse(parts[3]);
                checkoutList.Add(new CheckoutItem(item, due));
            }
        }

        Console.WriteLine("Checkout list loaded.");
    }

    static void ViewReceipt()
    {
        Console.WriteLine("===== Checkout Receipt =====");

        Console.Write("Enter number of days late for ALL items: ");
        var input = Console.ReadLine() ?? "";
        if (!int.TryParse(input.Trim(), out int late))
        {
            Console.WriteLine("Invalid input. Please enter a whole number.");
            return;
        }

        double total = 0;

        Console.WriteLine("ID   Title                        Type   Fee");
        Console.WriteLine("----------------------------------------------");

        foreach (var c in checkoutList)
        {
            double fee = c.CalculateLateFee(late);
            total += fee;
            Console.WriteLine($"{c.Item.Id,-5}{c.Item.Title,-28}{c.Item.Type,-8}${fee:F2}");
        }

        Console.WriteLine("----------------------------------------------");
        Console.WriteLine($"Total Late Fees: ${total:F2}");
    }
}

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
            string input = Console.ReadLine();
            int.TryParse(input, out choice);

            Console.WriteLine();

            if (choice == 1)
            {
                AddItem();
            }
            else if (choice == 2)
            {
                ViewCatalog();
            }
            else if (choice == 3)
            {
                CheckoutItem();
            }
            else if (choice == 4)
            {
                ReturnItem();
            }
            else if (choice == 5)
            {
                ViewReceipt();
            }
            else if (choice == 6)
            {
                SaveCheckoutList();
            }
            else if (choice == 7)
            {
                LoadCheckoutList();
            }
            else if (choice == 8)
            {
                Console.WriteLine("Goodbye! Thank you for using the Campus Library Checkout System.");
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }

            Console.WriteLine();
        }
    }

    // ========================= CATALOG LOAD =========================
    static void LoadCatalog()
    {
         if (File.Exists("catalog.txt"))
        {
            string[] lines = File.ReadAllLines("catalog.txt");

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim() == "") continue;

                string[] parts = lines[i].Split(',');

                int id = int.Parse(parts[0]);
                string title = parts[1];
                string type = parts[2];
                double fee = double.Parse(parts[3]);

                LibraryItem item = new LibraryItem(id, title, type, fee);
                catalog.Add(item);
            }
        }
        else
        {
            Console.WriteLine("No catalog.txt found, creating an empty file.");
            File.WriteAllText("catalog.txt", "");
        }
    }

    // ========================= MENU FUNCTIONS =========================
static void AddItem()
{
   Console.Write("Enter an ID for new Item: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Enter a Title for New Item: ");
        string title = Console.ReadLine();

        Console.Write("Enter the Item Type (Book/DVD): ");
        string type = Console.ReadLine();

        Console.Write("Enter Daily Late Fee for the New Item: ");
        double fee = double.Parse(Console.ReadLine());

        LibraryItem item = new LibraryItem(id, title, type, fee);
        catalog.Add(item);

        File.AppendAllText("catalog.txt", $"{id},{title},{type},{fee}\n");

        Console.WriteLine("New Item added.");
}

    static void ViewCatalog()
    {
        Console.WriteLine("===== Catalog Items =====");
        for (int i = 0; i < catalog.Count; i++)
        {
            LibraryItem item = catalog[i];
            Console.WriteLine(item.Id + " - " + item.Title + " (" + item.Type + ") Late Fee: $" + item.DailyLateFee);
        }
    }
    // ========================= CHECKOUT ITEM FUNCTION =========================
    static void CheckoutItem()
    {
        Console.Write("Enter an item ID to check out: ");
       int id = int.Parse(Console.ReadLine());

        LibraryItem found = null;

        // find the item
        for (int i = 0; i < catalog.Count; i++)
        {
            if (catalog[i].Id == id)
            {
                found = catalog[i];
                break;
            }
        }

        if (found == null)
        {
            Console.WriteLine("Item not found.");
            return;
        }

        // check if already checked out
        for (int i = 0; i < checkoutList.Count; i++)
        {
            if (checkoutList[i].Item.Id == id)
            {
                Console.WriteLine("This item is already checked out.");
                return;
            }
        }

        int daysAllowed = 7;
        if (found.Type == "DVD")
        {
            daysAllowed = 3;
        }

        DateTime dueDate = DateTime.Now.AddDays(daysAllowed);

        CheckoutItem c = new CheckoutItem(found, dueDate);
        checkoutList.Add(c);

        Console.WriteLine("Item has been checked out! Due on: " + dueDate.ToString("yyyy-MM-dd"));
    }
    // ========================= RETURN ITEM FUNCTION =========================
    static void ReturnItem()
    {
        Console.Write("Enter an item ID to return: ");
          int id = int.Parse(Console.ReadLine());

        CheckoutItem toRemove = null;

        for (int i = 0; i < checkoutList.Count; i++)
        {
            if (checkoutList[i].Item.Id == id)
            {
                toRemove = checkoutList[i];
                break;
            }
        }

        if (toRemove == null)
        {
            Console.WriteLine("Item not found in checkout list.");
            return;
        }

        checkoutList.Remove(toRemove);
        Console.WriteLine("Item has been returned.");
    }
    // ========================= SAVE CHECKOUT LIST FUNCTION =========================
    static void SaveCheckoutList()
    {
        StreamWriter writer = new StreamWriter("myCheckouts.txt");

        for (int i = 0; i < checkoutList.Count; i++)
        {
            writer.WriteLine(checkoutList[i].Item.Id + "," +
                              checkoutList[i].Item.Title + "," +
                              checkoutList[i].Item.Type + "," +
                              checkoutList[i].DueDate.ToString("yyyy-MM-dd"));
        }

        writer.Close();
        Console.WriteLine("Checkout list saved.");
    }
    // ========================= LOAD CHECKOUT LIST FUNCTION =========================
    static void LoadCheckoutList()
    {
         if (!File.Exists("myCheckouts.txt"))
        {
            Console.WriteLine("No saved checkout list found.");
            return;
        }

        checkoutList.Clear();

        string[] lines = File.ReadAllLines("myCheckouts.txt");

        for (int i = 0; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(',');

            int id = int.Parse(parts[0]);
            string dueDateText = parts[3];
            DateTime dueDate = DateTime.Parse(dueDateText);

            // find corresponding item in catalog
            LibraryItem match = null;
            foreach (LibraryItem item in catalog)
            {
                if (item.Id == id)
                {
                    match = item;
                    break;
                }
            }

            if (match != null)
            {
                checkoutList.Add(new CheckoutItem(match, dueDate));
            }
        }

        Console.WriteLine("Checkout list loaded.");
    }
    // ========================= VIEW RECEIPT FUNCTION =========================
    static void ViewReceipt()
    {
        Console.Write("Enter the number of late days for all items: ");
        int lateDays = int.Parse(Console.ReadLine());

        double total = 0;

        Console.WriteLine("===== Checkout Receipt =====");

        for (int i = 0; i < checkoutList.Count; i++)
        {
            CheckoutItem c = checkoutList[i];
            double fee = c.CalculateLateFee(lateDays);
            total += fee;

            Console.WriteLine(c.Item.Id + " - " + c.Item.Title + "  Fee: $" + fee);
        }

        Console.WriteLine("---------------------------");
        Console.WriteLine("Total Late Fees: $" + total);
    }
}

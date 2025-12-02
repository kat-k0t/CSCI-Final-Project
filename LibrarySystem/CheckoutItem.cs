using System;

public class CheckoutItem
{
    public LibraryItem Item { get; set; }
    public DateTime DueDate { get; set; }

    public CheckoutItem(LibraryItem item, DateTime due)
    {
        Item = item;
        DueDate = due;
    }

    public double CalculateLateFee(int daysLate)
    {
        if (daysLate <= 0) return 0;
        return daysLate * Item.DailyLateFee;
    }

    public override string ToString()
    {
        return $"{Item.Id},{Item.Title},{Item.Type},{DueDate:yyyy-MM-dd}";
    }
}

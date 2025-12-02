public class LibraryItem
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Type { get; set; }
    public double DailyLateFee { get; set; }

    public LibraryItem(int id, string title, string type, double fee)
    {
        Id = id;
        Title = title;
        Type = type;
        DailyLateFee = fee;
    }

    public override string ToString()
    {
        return $"{Id} - {Title} ({Type})  Late Fee: ${DailyLateFee}/day";
    }
}

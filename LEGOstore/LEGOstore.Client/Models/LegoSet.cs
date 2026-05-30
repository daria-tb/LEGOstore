namespace LEGOstore.Client.Models;

public class LegoSet
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string Theme { get; set; } = "";

    public int Pieces { get; set; }

    public decimal Price { get; set; }

    public string ImageUrl { get; set; } = string.Empty;
}
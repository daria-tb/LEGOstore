namespace LEGOstore.Client.Models;

public class CartItem
{
    public LegoSet Product { get; set; } = null!;

    public int Quantity { get; set; }
}
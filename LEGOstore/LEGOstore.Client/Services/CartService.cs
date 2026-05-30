using LEGOstore.Client.Models;

namespace LEGOstore.Client.Services;

public class CartService
{
    private readonly List<CartItem> _items = new();
    public event Action? OnChange;

    public List<CartItem> GetItems() => _items.ToList();

    public void AddProduct(LegoSet product)
    {
        var item = _items.FirstOrDefault(i => i.Product.Id == product.Id);
        if (item == null) _items.Add(new CartItem { Product = product, Quantity = 1 });
        else item.Quantity++;
        NotifyStateChanged();
    }

    public void RemoveProduct(LegoSet product)
    {
        var item = _items.FirstOrDefault(i => i.Product.Id == product.Id);
        if (item != null)
        {
            item.Quantity--;
            if (item.Quantity <= 0) _items.Remove(item);
            NotifyStateChanged();
        }
    }

    public int GetItemQuantity(LegoSet product) => _items.FirstOrDefault(i => i.Product.Id == product.Id)?.Quantity ?? 0;
    
    public void Clear() { _items.Clear(); NotifyStateChanged(); }

    public decimal GetTotalPrice() => _items.Sum(i => i.Product.Price * i.Quantity);
    
    public int GetTotalCount() => _items.Sum(i => i.Quantity);

    private void NotifyStateChanged() => OnChange?.Invoke();
}
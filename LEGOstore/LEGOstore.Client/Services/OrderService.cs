using LEGOstore.Client.Models;

namespace LEGOstore.Client.Services;

public class OrderService
{
    private List<Order> _orders = new();
    private int _nextId = 1;

    public void PlaceOrder(Order order)
    {
        order.Id = _nextId++;
        order.OrderDate = DateTime.Now;
        _orders.Add(order);
    }

    public List<Order> GetAllOrders() => _orders;
}
using System;
using System.Collections.Generic;
using LabPractical;

public class Order
{
    private List<OrderItem> items = new List<OrderItem>();

    public void AddItem(int productId, int quantity)
    {
        if (quantity <= 0)
        {
            Console.WriteLine("Invalid quantity");
            return;
        }

        items.Add(new OrderItem(productId, quantity));
        Console.WriteLine("Item added");
    }

    public void RemoveItem(int productId)
    {
        items.RemoveAll(x => x.ProductId == productId);
        Console.WriteLine("Item removed");
    }

    public void ShowOrder()
    {
        Console.WriteLine("Order Summary:");

        foreach (var item in items)
        {
            Console.WriteLine($"Product: {item.ProductId}, Quantity: {item.Quantity}");
        }
    }
}

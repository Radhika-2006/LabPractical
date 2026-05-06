using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Order order = new Order();

        order.AddItem(1, 2); // productId=1, quantity=2
        order.AddItem(2, 3);

        order.RemoveItem(1);

        order.ShowOrder();

        Console.ReadLine();
    }
}

public class OrderItem
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }

    public OrderItem(int productId, int quantity)
    {
        ProductId = productId;
        Quantity = quantity;
    }
}
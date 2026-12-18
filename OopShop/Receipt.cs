namespace OopShop;

public static class Receipt
{
    public static void Print(Order order)
    {
        Console.WriteLine("=== ONLINE RECEIPT ===");
        // TODO: Print each product
        Console.WriteLine($"Total: {order.GetTotal()} RON");
    }
}

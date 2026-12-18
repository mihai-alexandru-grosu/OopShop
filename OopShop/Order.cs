namespace OopShop;

public class Order
{
    private readonly List<Product> _products = new();

    public IReadOnlyList<Product> Products => _products;

    public void Add(Product product)
    {
        _products.Add(product);
    }

    public int GetTotal()
    {
        return 0; // TODO: Sum the prices
    }
}

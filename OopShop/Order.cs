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
        int total = 0;
        foreach (var p in _products)
            total += p.Price;

        return total;
    }
}

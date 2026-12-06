using Products;

namespace Store;

public class Stock<T> where T : IProduct
{
    private readonly List<T> products;

    public Stock()
    {
        this.products = new List<T>();
    }

    public void Add(T item)
    {
        if (item == null) { return; }
        
        foreach (var product in products)
        {
            if (object.ReferenceEquals(product,item))
            {
                throw new DuplicitProductException(item);
            }
        }
        
        products.Add(item);
    }

    public List<T> Filter(FilterEvaluator filterEvaluator)
    {
        List<T> filtered = new List<T>();

        foreach (var product in products)
        {
            if (filterEvaluator.IsMatch(product))
            {
                filtered.Add(product);
            }
        }
        
        return filtered;
    }

}
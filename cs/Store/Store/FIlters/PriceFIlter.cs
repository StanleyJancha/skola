using Products;
using Store;

namespace Filters;

public class PriceFilter:IFilter
{
    private int? MaxPrice { get; }
    private int? MinPrice { get; }

    public PriceFilter(int? maxPrice, int? minPrice)
    {
        if (maxPrice == null && minPrice == null)
        {
            throw new InvalidFilterArgumentsException("Filter has no maxPrice nor minPrice");
        }
        
        MaxPrice = maxPrice;
        MinPrice = minPrice;
    }

    public bool IsMatch(IProduct item)
    {
        if (MaxPrice != null)
        {
            if (MaxPrice > item.Price) return false;
        }
        if (MinPrice != null)
        {
            if (MinPrice < item.Price) return false;
        }

        return true;
    }
    
}
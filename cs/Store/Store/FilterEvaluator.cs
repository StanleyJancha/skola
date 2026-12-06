using Products;
using Filters;

namespace Store;

public class FilterEvaluator
{
    private List<IFilter> filters;

    public FilterEvaluator()
    {
        filters = new List<IFilter>();
    }

    public void Add(IFilter filter)
    {
        if (filters.Contains(filter))
        {
            return;
        }
        
        filters.Add(filter);
    }
    
    public bool IsMatch(IProduct item)
    {
        foreach (IFilter filter in filters)
        {
            if (!filter.IsMatch(item))
            {
                return false;
            }
        }
        return true;
    }
}
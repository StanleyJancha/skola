using Products;
using Store;

namespace Filters;

public class WidthFilter :IFilter
{
    private int? MaxWidth { get; }
    private int? MinWidth { get; }

    public WidthFilter(int? maxWidth, int? minWidth)
    {
        if (maxWidth == null && minWidth == null)
        {
            throw new InvalidFilterArgumentsException("Filter has no maxWidth not minWidth");
        }
        
        MaxWidth = maxWidth;
        MinWidth = minWidth;
    }
    public bool IsMatch(IProduct item)
    {
        if (item is IPhysicalProduct physicalProduct)
        {
            if (MaxWidth != null)
            {
                if (MaxWidth > physicalProduct.Width) return false;
            }
            if (MinWidth != null)
            {
                if (MinWidth < physicalProduct.Width) return false;
            }

            return true;
        }
        return false;
    }
}
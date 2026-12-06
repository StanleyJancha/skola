using Products;

namespace Filters;

public interface IFilter
{
    bool IsMatch(IProduct item);
}
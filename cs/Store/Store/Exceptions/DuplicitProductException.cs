using Products;

namespace Store;

public class DuplicitProductException: Exception
{
    public IProduct product { get; private set; }
    public DuplicitProductException(IProduct product):base("Duplicit product " + product.ToString())
    {
        
    }
}
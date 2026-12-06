namespace Products;

public class Voucher: IProduct
{
    public string Name { get;  set;}
    public double Price { get;  set;}

    public Voucher(string name, double price)
    {
        Name = name;
        Price = price;
    }
}
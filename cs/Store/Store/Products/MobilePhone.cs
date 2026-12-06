namespace Products;

public class MobilePhone : IPhysicalProduct
{
    public string Name { get;  set;}
    public double Price { get;  set;}
    public double Height { get;  set;}
    public double Length { get;  set;}
    public double Width { get;  set;}

    public MobilePhone(string name, double price, double height, double length, double width)
    {
        Name = name;
        Price = price;
        Height = height;
        Length = length;
        Width = width;
    }
}
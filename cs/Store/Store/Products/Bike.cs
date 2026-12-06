namespace Products;

public class Bike : IPhysicalProduct,IWheeledVehicle 
{
    public string Name { get; set; }
    public double Price { get;  set;}
    
    public double Height { get;  set;}
    public double Length { get;  set;}
    public double Width { get;  set;}
    
    public int WheelCount { get;  set;}

    public Bike(string name, double price, double height, double length, double width, int wheelCount)
    {
        Name = name;
        Price = price;
        Height = height;
        Length = length;
        Width = width;
        WheelCount = wheelCount;
    }
}
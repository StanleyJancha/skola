namespace Products;

public interface IPhysicalProduct : IProduct
{
    double Height { get; }
    double Length { get; }
    double Width { get; }
}
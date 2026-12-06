
using Store;
using Products;

Stock<IProduct> stock = new Stock<IProduct>();


try
{
    stock.Add(new Bike("kolo", 500, 50, 120, 10, 2));

    Voucher voucher = new Voucher("poukaz", 200);
    
    stock.Add(voucher);
    // stock.Add(voucher);
}
catch (Exception e)
{
    Console.WriteLine(e);
    throw;
}



namespace cv5;
class Secretary : MonthlySalaryEmployee
{
    public Secretary(string name, int age) : base(name, age, 20000)
    {
    }

    public override double GetSalary()
    {
        return base.GetSalary();
    }

    public override string ToString()
    {
        return $"Pozice: sekretarka\n"+ base.ToString();
    }

    public override void PrintInfo()
    {
        Console.WriteLine(ToString());
    }

    
}
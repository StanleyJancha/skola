namespace cv5;

class Worker : HourlySalaryEmployee
{
    public Worker(string name, int age) : base(name, age, 130)
    {
    }

    public override double GetBonus()
    {
        return base.GetBonus() + ((HoursWorked > 160)?5000:0);
    }
    
}
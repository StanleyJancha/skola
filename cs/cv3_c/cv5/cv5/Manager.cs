namespace cv5;


class Manager : MonthlySalaryEmployee
{
    public Manager(string name, int age) : base(name, age, 80000)
    {
    }

    public override double GetSalary()
    {
        return base.GetSalary() + this.Age * 500 + GetBonus();
    }

    public override string ToString()
    {
        return $"Pozice Manager\n"+ base.ToString();
    }

    public override void PrintInfo()
    {
        Console.WriteLine(ToString());
    }
}


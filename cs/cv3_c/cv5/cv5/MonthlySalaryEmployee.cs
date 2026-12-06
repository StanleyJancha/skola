namespace cv5;


abstract class MonthlySalaryEmployee: Employee
{
    protected MonthlySalaryEmployee(string name, int age,double monthlySalary): base(name,age)
    {
        MonthlySalary = monthlySalary;
    }
    
    public double MonthlySalary { get; set; }
    
    public override double GetSalary()
    {
        return MonthlySalary + GetBonus();
    }
    
 
}


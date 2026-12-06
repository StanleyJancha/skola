namespace cv5;


abstract class HourlySalaryEmployee: Employee
{
    protected HourlySalaryEmployee(string name, int age,double hourlySalary): base(name,age)
    {
        HourlySalary = hourlySalary;
        HoursWorked = 0;
    }


    public double HourlySalary { get; set; }
    public double HoursWorked { get; set; }
    
    public override double GetSalary()
    {
        return HourlySalary * HoursWorked + GetBonus();
    }
}







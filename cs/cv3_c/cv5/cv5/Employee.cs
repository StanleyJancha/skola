namespace cv5;


abstract class Employee : Person
{
    public Employee(string name, int age) : base(name,age){}
    public abstract double GetSalary();

    public virtual double GetBonus()
    {
        return 0;
    }

    public static bool operator == (Employee e1, Employee e2)
    {
        //     if (ReferenceEquals(e1, e2)) return true;
        //     if (e1 is null || e2 is null) return false;
        return e1?.GetSalary() == e2.GetSalary();
    }
    public static bool operator != (Employee e1, Employee e2)
    {
        // return e1?.GetSalary() != e2.GetSalary();
        return !(e1 == e2);
    }
    
    public static bool operator > (Employee e1, Employee e2)
    {
        return e1?.GetSalary() < e2.GetSalary();
    }
    
    public static bool operator < (Employee e1, Employee e2)
    {
        return e1?.GetSalary() < e2.GetSalary();
    }

    public override bool Equals(object? obj)
    {
        return obj is Employee other && this == other;
    }

    public override int GetHashCode()
    {
        return base.GetHashCode();
    }
}

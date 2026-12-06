namespace cv5;

public class Person
{
    public Person(string name, int age)
    {
        this.name = name;
        this.Age = age;
    }

    private readonly string name;
    protected int Age { get; }

    public override string ToString()
    {
        return $"Name: {name}\nAge: {Age}\n";
    }

    public virtual void PrintInfo()
    {
        Console.WriteLine(ToString());
    }
}

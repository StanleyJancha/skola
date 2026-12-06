namespace cv8;

public class Contact
{
    public Contact()
    {
    }

    public Contact(string name, int? age, string email, double weight, bool isAlive)
    {
        Name = name;
        Age = age;
        Email = email;
        Weight = weight;
        IsAlive = isAlive;
    }

    public string Name { get; set; }
    public int? Age { get; set; }
    public string Email { get; set; }
    public double Weight { get; set; }
    public bool IsAlive { get; set; }

    public override string ToString()
    {
        return $"{Name},{Age},{Email},{Weight},{IsAlive}";
    }
}
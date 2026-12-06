using System.Text;
namespace Database;

public class Person
{
    #region Feidls
    private uint? age;
    private string? name;
    private GenderEnum? gender;
    #endregion
    
    #region Properties
    
    public uint? Age
    {
        get => age;
        set
        {
            if (age < 0 || age > 150)
            {
                age = null;
            }

            age = value;
        }
    }

    public GenderEnum? Gender
    {
        get => gender;
        set => gender = value;

    }
    
    public string Name { get; set; }
    
    public bool IsAdult {get => Age >= 18;}
    
    #endregion
    
    #region Methods

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"Age: {this.age}");
        return sb.ToString();
    }
    #endregion

}
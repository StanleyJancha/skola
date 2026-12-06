namespace Database;

public class PopulationDatabase
{
    private int Counter { get; set; } = 0;
    private Person[] data = new Person[0];



    public bool Add(Person p)
    {
        if (p == null) return false;
        if (data.Length == Counter)
        {
            Array.Resize<Person>(ref data,data.Length * 2);
        }

        data[Counter] = p;
        Counter++;

        return true;
    }

    public uint AdultCount
    {
        get
        {
            uint c = 0;
            for (int i = 0; i < Counter; i++)
            {
                if (data[i].IsAdult) c++;
            }

            return c;
        }
    }
}

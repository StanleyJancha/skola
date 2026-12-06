using System.Collections;

namespace cv10;

public class IntArray: IEnumerable<int>
{
    private const int DEFAULT_CAPACITY = 64;
    
    private int[] data;
    private int counter;
    private int capaciy;

    public IntArray()
    {
        data = new int[DEFAULT_CAPACITY];
        this.capaciy = DEFAULT_CAPACITY;
        this.counter = 0;
    }
    
    public IntArray(int capacity)
    {
        data = new int[capacity];
        this.capaciy = capacity;
        this.counter = 0;
    }
    
    public bool Add(int x)
    {
        try
        {
            if (data == null)
            {
                data = new int[DEFAULT_CAPACITY];
                counter = 0;
            }

            if (counter >= data.Length)
            {
                Array.Resize(ref data, data.Length * 2);
            }

            data[counter++] = x;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return false;
        }
        
        return true;
    }

    public IEnumerator<int> GetEnumerator()
    {
        // for (int i = 0; i < data.Length; i++)
        // {
        //     if (i % 2 == 0)
        //     {
        //         yield return data[i];
        //     }
        // }

        // for (int i = 0; i < counter; i += 2)
        // {
        //     yield return data[i];
        // }

        return new IMyEnumarator(data, counter);

    }


    public IEnumerable<int> Multiply(int factor)
    {
        for (int i = 0; i < counter; i++)
        {
            yield return data[i] * factor;
        }
        
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
    
    
}
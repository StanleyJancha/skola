using System.Collections;

namespace cv10;

public class IMyEnumarator: IEnumerator<int>
{
    private int[] data;
    private int counter;
    
    public int index = -2;


    public IMyEnumarator(int[] _data, int _counter)
    {
        data = _data;
        counter = _counter;
    }
    
    public int Current => data[index];

    object IEnumerator.Current => Current;

    
    public bool MoveNext()
    {
        index += 2;
        return index < counter;
    }

    public void Reset()
    {
        index = -2;
    }



    public void Dispose()
    {
        throw new NotImplementedException();
    }
}
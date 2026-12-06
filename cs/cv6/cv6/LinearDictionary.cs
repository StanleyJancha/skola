namespace cv6;

public class LinearDictionary<TKey, TValue,U>
{
    private List<KeyValuePair<TKey, TValue>> data;

    public LinearDictionary()
    {
        data = new List<KeyValuePair<TKey, TValue>>();
    }

    int IndexOf(TKey key)
    {
        for (int j = 0; j < data.Count; j++)
        {
            if (key.Equals(data[j]))
            {
                return j;
            }
        }

        return -1;
    }
    
    TValue GetValue(TKey key)
    {
        return GetPair(key).Value;
    }
    
    KeyValuePair<TKey,TValue> GetPair(TKey key)
    {
        if (key == null) throw new Exception();
        int i = IndexOf(key);
        if (i == -1) throw new Exception();

        return data[i];
    }
    
    bool Set(TKey key, TValue value)
    {
        if (key == null) throw new Exception();
        int i = IndexOf(key);

        if (i != -1)
        {
            data[i].Value = value;
        }
        else
        {
            data.Add(new KeyValuePair<TKey, TValue>(key, value));
        }

        return true;
    }

    List<U>? ToList<U>()
    {
        List<U> list = new List<U>();

        foreach (var pair in data)
        {
            if (pair.Value is U typed)
            {
                list.Add(typed);
            }
        }

        return list;
    }

    U[]? ToArray<U>()
    {
        return this.ToList<U>()?.ToArray() ?? null;
    }
}
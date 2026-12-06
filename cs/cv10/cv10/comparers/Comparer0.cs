namespace cv10.comparers;

public class Comparer0 : IComparer<int>
{
    public int Compare(int x, int y)
    {
        if ((x % 2) == (y % 2))
        {
            return x - y;
        }

        return x % 2 == 0 ? -1 : 1;
    }
}
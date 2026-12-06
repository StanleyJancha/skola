namespace cv6;

public class ArrayHelper
{
    public static void Swap<T>(T[] array, int i, int j)
    {
        T tmp = array[i];
        array[i] = array[j];
        array[j] = tmp;
    }
    
    public static T[] Concat<T>(T[] a1,T[] a2)
    {
        T[] tmp = new T[a1.Length + a2.Length];
        Array.Copy(a1,tmp,a1.Length);
        Array.Copy(a2,0,tmp,a1.Length,a2.Length);
        return tmp;
    }
}
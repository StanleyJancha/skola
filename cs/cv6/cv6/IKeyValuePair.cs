namespace cv6;

public interface IKeyValuePair<K,V>
{
    K Key { get; }
    V Value { get; }

}
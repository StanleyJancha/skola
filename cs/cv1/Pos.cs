namespace cv1;

public class Pos
{
    public Pos(uint x, uint y)
    {
        X = x;
        Y = y;
    }

    public uint X { get; set; }
    public uint Y { get; set; }

    static public bool cmp(Pos pos1, Pos pos2)
    {
        return (pos1.X == pos2.X && pos1.Y == pos2.Y);
    }

    static public Pos add(Pos pos1, Pos pos2)
    {
        return new Pos(pos1.X + pos2.X,pos1.Y + pos2.Y);
    }
}
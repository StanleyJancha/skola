using System;

namespace cv1;

public class Brick
{
    // relative to the positin of the compositeBrick
    public Pos Pos { get; set; }

    public ConsoleColor Color { get; set; } = ConsoleColor.Red;


    public Brick(Pos pos, ConsoleColor color)
    {
        Pos = pos;
        this.Color = color;
    }
    
}
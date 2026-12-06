using System;
using System.Collections.Generic;
using System.Threading;

namespace cv1;

public class Game
{
    /// <summary>
    /// 2D array representing the visual grid
    /// </summary>
    private bool[][] stage;
    
   /// <summary>
   /// Stores the shape that is currently falling and being controlled by the player
   /// </summary>
    public CompositeBrick? ActiveShape { get; set; } = null;
   
   
    public CompositeBrick BuiltShapes { get; set; } = null;
    /// <summary>
    /// Dimensions of the playing grid
    /// </summary>
    public uint[] Dim = {10,12};

    /// <summary>
    /// Game time in milliseconds
    /// </summary>
    public uint GameTimeMs = 0;

    /// <summary>
    /// Possible actions performed by the player
    /// </summary>
    public enum KeybindActions
    {
        Left,Right
    }

    /// <summary>
    /// Dictionary of keybinds to actions
    /// </summary>
    public Dictionary<ConsoleKey, KeybindActions> Keybinds = new ()
    {
        [ ConsoleKey.LeftArrow ] = KeybindActions.Left,
        [ ConsoleKey.RightArrow ] = KeybindActions.Right,
    };

    /// <summary>
    /// Saved last input until action
    /// </summary>
    public ConsoleKeyInfo? KeyInfo { get; set; }

    public uint Score = 0;
    
    /// <summary>
    /// Constructor for THE GAME. Initializes stage 2d array
    /// </summary>
    public Game()
    {
        stage = new bool[Dim[1]][];
        for (int i = 0; i < stage.Length; i++)
        {
            stage[i] = new bool[Dim[0]];
        }

        BuiltShapes = new CompositeBrick(new Pos(0,0),ConsoleColor.DarkYellow,CBShapes.EMPTY);
    }

    /// <summary>
    /// Starts the game. Has while(true) gameloop. Calling handleInput(), mainloop() and managing time
    /// </summary>
    public void run()
    {
        KeyInfo = null;
        
        while (true)
        {
            handleInput();
            if (GameTimeMs % 300 == 0)
            {
                if(!MainLoop())break;
            }
            // lepsi holub v hrsi ney straka na strese
            GameTimeMs += 30;
            Thread.Sleep(30);
        }
        Console.Clear();
        Console.WriteLine("Game ended");
        Console.WriteLine("New score: " + this.Score);
        
    }
    /// <summary>
    /// Looks for input from the player
    /// </summary>
    private void handleInput()
    {
        while (Console.KeyAvailable)
        {
            KeyInfo = Console.ReadKey(true);
        }
    }

    // false if game ended
    private bool MainLoop()
    {
        if (ActiveShape == null)
        {
            ActiveShape = Spawn(new Pos(3,0));
            if (ActiveShape == null) return false;
        }
        Move();
        this.Score += CheckForFullRows() * 100;
        PrintStage();
        PrintScore();
        if (this.KeyInfo.HasValue)
        {
            Console.WriteLine(this.KeyInfo.Value.KeyChar);
        }
        return true;
    }

    private uint CheckForFullRows()
    {
        Dictionary<uint, List<Brick>> bricksInLevels = new Dictionary<uint, List<Brick>>();

        uint fullRowsFound = 0;

        for (uint i = 0; i < this.Dim[1]; i++)
        {
            bricksInLevels.Add(i,new List<Brick>());
        }
        
        foreach (var brick in BuiltShapes.Parts)
        {
            bricksInLevels[brick.Pos.Y].Add(brick);
        }

        foreach (var level in bricksInLevels)
        {
            if (level.Value.Count == this.Dim[0])
            {
                RemoveRow(ref bricksInLevels,level.Key);
                fullRowsFound++;
            }
        }

        return fullRowsFound;
    }

    private void RemoveRow(ref Dictionary<uint, List<Brick>> bricksInLevels, uint rowIndex)
    {
        foreach (var brick in bricksInLevels[rowIndex])
        {
            this.BuiltShapes.Parts.Remove(brick);
        }
        
        for (uint i = rowIndex-1; i > 0; i--)
        {
            foreach (var brick in bricksInLevels[i])
            {
                brick.Pos.Y += 1;
            }
        }
    }

    private void Move()
    {
        if (ActiveShape != null)
        {
            ActiveShape.move(this);
        }
    }

    public void PrintStage()
    {
        Console.Clear();

        for (int y = 0; y < this.Dim[1]; y++)
        {
            for (int x = 0; x < this.Dim[0]; x++)            
            {
                // Console.ForegroundColor = (y)?ConsoleColor.Red:ConsoleColor.Gray;
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.Write("\u2588\u2588");
            }
            Console.WriteLine();
        }

        
        foreach (var brick in BuiltShapes.Parts)
        {
            Console.SetCursorPosition((int)brick.Pos.X * 2, (int)brick.Pos.Y);

            Console.ForegroundColor = brick.Color;
            Console.Write("\u2588\u2588");
            Console.SetCursorPosition(0, 0);

        }

        if (ActiveShape != null)
        {
            foreach (var brick in ActiveShape.Parts)
            {
                Console.SetCursorPosition((int)ActiveShape.Pos.X * 2 + (int)brick.Pos.X * 2, (int)ActiveShape.Pos.Y +(int)brick.Pos.Y);

                Console.ForegroundColor = brick.Color;
                Console.Write("\u2588\u2588");
                Console.SetCursorPosition(0, 0);

            }
        }

    }

    private void PrintScore()
    {
        Console.SetCursorPosition(0,(int)this.Dim[1]);
        Console.WriteLine("Score: " + this.Score);
    }

    private CompositeBrick? Spawn(Pos pos)
    {
        Random r = new Random();

        ConsoleColor[] colors = new[] { ConsoleColor.Red, ConsoleColor.Yellow, ConsoleColor.Cyan, ConsoleColor.Green };
        ConsoleColor color = colors[r.Next(0,4)];
        
        CBShapes cbShape = 0;
        
        int rInt = r.Next(0,CompositeBrick.shapes.Count);

        cbShape = (CBShapes)rInt;
        

        CompositeBrick newShape = new CompositeBrick(pos, color, cbShape);
        
        CompositeBrick.CollisionReturn collision = newShape.isCollidingWith(this,this.BuiltShapes);
        if (collision != CompositeBrick.CollisionReturn.NONE)
        {
            return null;
        }
        

        return newShape;
    }

    public void PlaceShape(CompositeBrick compositeBrick)
    {
        compositeBrick.setColor(ConsoleColor.Red);
        compositeBrick.Pos.Y -= 1;
            
        foreach (var brick in compositeBrick.Parts)
        {
            brick.Pos = Pos.add(brick.Pos, compositeBrick.Pos);
        }
            
        this.BuiltShapes.Parts.AddRange(compositeBrick.Parts);
            
        this.ActiveShape = null;
    }
}
using System;
using System.Collections.Generic;
using System.Numerics;

namespace cv1;

public enum CBShapes
{
    T,O,Z,I,S,L,J,EMPTY
}

public class CompositeBrick
{

    public static Dictionary<CBShapes,bool[,]> shapes =
        new Dictionary<CBShapes, bool[,]>
        {
            {CBShapes.O,new bool[,] {{true,true},{true,true}}},
            {CBShapes.T,new bool[,] {{true,true,true},{false,true,false},{false,true,false}}},
            {CBShapes.Z,new bool[,] {{true,true,false},{false,true,true}}},
            {CBShapes.S,new bool[,] {{false,true,true},{true,true,false}}},
            {CBShapes.I,new bool[,] {{true},{true},{true}}},
            {CBShapes.J,new bool[,] {{false,true},{false,true},{true,true}}},
            {CBShapes.L,new bool[,] {{false,true},{false,true},{true,true}}},
        };

    private static void shapeToParts(CBShapes shapeEnum, List<Brick> parts,Pos pos, ConsoleColor color)
    {

        if (!CompositeBrick.shapes.TryGetValue(shapeEnum,out var shapeAsBoolMatrix))
        {
            throw new Exception("The shape doesnt exist");
        }
        
        
        for (uint y = 0; y < shapeAsBoolMatrix.GetLength(0); y++)
        {
            for (uint x = 0; x < shapeAsBoolMatrix.GetLength(1); x++)
            {
                if (shapeAsBoolMatrix[y,x])
                {
                    parts.Add(new Brick(new Pos(x,y),color));
                }
            }
        }
    }

    public List<Brick> Parts;

    public Pos Pos { get; set; }

    public CompositeBrick(Pos pos, ConsoleColor color,CBShapes shape)
    {
        Parts = new List<Brick>();
        this.Pos = pos;
        if (shape != CBShapes.EMPTY)
        {
            shapeToParts(shape,Parts,pos,color);
        }
    }

    public enum CollisionReturn
    {
        NONE, BLOCK,OUTOFBOUNDS,FLOOR,ERROR
    }

    public CollisionReturn isCollidingWith(Game game, CompositeBrick otherShape)
    {
        if (!this.Equals(otherShape)) {
            foreach (var part in Parts)
            {
                foreach (var otherShapePart in otherShape.Parts)
                {
                    if (Pos.cmp(Pos.add(this.Pos, part.Pos), Pos.add(otherShape.Pos, otherShapePart.Pos)))
                    {
                        return CollisionReturn.BLOCK;
                    }
                }
            }
        }
        foreach (var part in Parts)
        {
            if (Pos.add(this.Pos,part.Pos).Y > game.Dim[1] - 1)
            {
                return CollisionReturn.FLOOR;
            }
        }

        return CollisionReturn.NONE;
    }

    public Pos simpleBoundSize()
    {
        Pos boundSize = new Pos(0,0);
        foreach (var part in Parts)
        {
            if (part.Pos.X > boundSize.X) boundSize.X = part.Pos.X;
            if (part.Pos.Y > boundSize.Y) boundSize.Y = part.Pos.Y;
        }

        return boundSize;
    }


    public CollisionReturn move(Game game)
    {
        if (game.KeyInfo.HasValue)
        {
            bool keybindActions = game.Keybinds.TryGetValue(game.KeyInfo.Value.Key,out Game.KeybindActions action);
            if (keybindActions)
            {
                if (keybindActions)
                {
                    int moveBy = 0;
                    
                    switch (action)
                    {
                        case Game.KeybindActions.Left:
                        {
                            game.KeyInfo = null;
                            moveBy = -1 * ((this.Pos.X > 0) ? 1 : 0);
                        }
                            break;
                        case Game.KeybindActions.Right:
                        {
                            game.KeyInfo = null;
                            moveBy = (this.Pos.X + this.simpleBoundSize().X < game.Dim[0] - 1) ? 1 : 0;
                        }
                            break;
                    }
                    
                    this.Pos.X += (uint)moveBy;
                    
                    
                    CollisionReturn collisionLR = this.isCollidingWith(game,game.BuiltShapes);
                    if (collisionLR != CollisionReturn.NONE)
                    {
                        this.Pos.X -= (uint)moveBy;
                    }
                    
                    
                }
            }
        }
        
        this.Pos.Y += 1;
        
        
        CollisionReturn collision = CollisionReturn.NONE;
        
        collision = this.isCollidingWith(game, game.BuiltShapes);
        
        if (collision == CollisionReturn.FLOOR || collision == CollisionReturn.BLOCK)
        {
            game.PlaceShape(this);
        }
        
        return collision;
    }

    public void Rotate()
    {
        foreach (var brick in Parts)
        {
            
        }
    }
    
    public void setColor(ConsoleColor color)
    {
        foreach (var part in Parts)
        {
            part.Color = color;
        }
    }
    
}
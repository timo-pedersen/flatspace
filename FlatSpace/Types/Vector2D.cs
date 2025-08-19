using Microsoft.Xna.Framework;

namespace FlatSpace;

public struct Vector2D
{
    public double X;
    public double Y;

    public Vector2D(double x, double y)
    {
        X = x;
        Y = y;
    }

    public static Vector2D operator +(Vector2D a, Vector2D b) => new Vector2D(a.X + b.X, a.Y + b.Y);
    public static Vector2D operator -(Vector2D a, Vector2D b) => new Vector2D(a.X - b.X, a.Y - b.Y);
    public static Vector2D operator *(Vector2D a, double scalar) => new Vector2D(a.X * scalar, a.Y * scalar);
    public static Vector2D operator /(Vector2D a, double scalar) => new Vector2D(a.X / scalar, a.Y / scalar);
    
    public double Length() => Math.Sqrt(X * X + Y * Y);
    
    public double LengthSquared() => X * X + Y * Y;
    
    public Vector2D Normalize()
    {
        double length = Length();
        if (length == 0) return new Vector2D(0, 0);
        return new Vector2D(X / length, Y / length);
    }
    
    public override string ToString() => $"({X}, {Y})";
    
    public static Vector2D Zero => new Vector2D(0, 0);
    
    public static Vector2 ToVector2(Vector2D v) => new Vector2((float)v.X, (float)v.Y);
    public Vector2 v => new Vector2((float)X, (float)Y);
}
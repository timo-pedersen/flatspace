using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlatSpace.SpaceObjects;

public abstract class BigRoundObject : BaseSpaceObject, IBigRoundThing
{
    public int Divisions { get; set; } = 32;
    public Color Color { get; set; } = Color.White;
    public float Thickness { get; set; } = 2f;
    public double Radius { get; set; }

    protected virtual void DrawCircle(SpriteBatch sb, Vector2D screenPos, double zoom)
    {
        var drawRadius = (float)(Radius * zoom);
        if (drawRadius > 1f) // Only draw if visible
        {
            Engine.DrawCircle(sb, screenPos, drawRadius, Color, Thickness);
        }
    }

}
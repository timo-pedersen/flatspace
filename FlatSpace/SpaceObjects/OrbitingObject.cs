using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlatSpace.SpaceObjects;

public abstract class OrbitingObject : BigRoundObject, IFixedOrbitThing
{
    public double OrbitRadius { get; set; }
    public double OrbitStartAngle { get; set; }
    public double OrbitSpeed { get; set; }
    public double OrbitAngle { get; set; }
    public IFixedOrbitThing Parent { get; set; }

    public virtual void UpdateOrbitPosition(DateTime time)
    {
        OrbitAngle = (time - Constants.OrbitStartTime).TotalSeconds * OrbitSpeed + OrbitStartAngle;

        if (Parent != null)
        {
            var orbitOffset = new Vector2D(
                Math.Cos(OrbitAngle) * OrbitRadius,
                Math.Sin(OrbitAngle) * OrbitRadius
            );
            Position = Parent.Position + orbitOffset;
        }
    }

    public virtual void DrawOrbit(SpriteBatch sb, Vector2D parentScreenPos, double zoom)
    {
        var orbitScreenRadius = (float)(OrbitRadius * zoom);
        if (orbitScreenRadius > 5f) // Only draw orbit if reasonably visible
        {
            Engine.DrawCircle(sb, parentScreenPos, orbitScreenRadius,
                Color.Gray * 0.3f, 1f);
        }
    }
}
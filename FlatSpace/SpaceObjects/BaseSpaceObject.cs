
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlatSpace.SpaceObjects;

public abstract class BaseSpaceObject : IThingInSpace
{
    public string Name { get; set; }
    public double Mass { get; set; }
    public Vector2D Position { get; set; }

    public abstract void Draw(SpriteBatch sb, Vector2D playerPos, double zoom);
}
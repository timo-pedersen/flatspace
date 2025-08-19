using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlatSpace.SpaceObjects;

public class Moon : OrbitingObject
{
    public override void Draw(SpriteBatch sb, Vector2D playerPos, double zoom)
    {
        // Update orbital position
        UpdateOrbitPosition(DateTime.Now);

        var screenPos = Position - playerPos;

        // Draw orbit path (smaller/dimmer for moons)
        if (Parent != null)
        {
            var parentScreenPos = Parent.Position - playerPos;
            DrawOrbit(sb, parentScreenPos, zoom);
        }

        // Draw moon
        DrawCircle(sb, screenPos, zoom);
    }
}
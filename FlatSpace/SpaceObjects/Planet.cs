using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlatSpace.SpaceObjects;

public class Planet : OrbitingObject
{
    public List<Moon> Moons { get; set; } = new();

    public override void Draw(SpriteBatch sb, Vector2D playerPos, double zoom)
    {
        // Update orbital position
        UpdateOrbitPosition(DateTime.Now);

        var screenPos = Position - playerPos;

        // Draw orbit path
        if (Parent != null)
        {
            var parentScreenPos = Parent.Position - playerPos;
            DrawOrbit(sb, parentScreenPos, zoom);
        }

        // Draw planet
        DrawCircle(sb, screenPos, zoom);

        // Draw moons
        foreach (var moon in Moons)
        {
            moon.Draw(sb, playerPos, zoom);
        }
    }
}
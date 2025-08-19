using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlatSpace;

public static class Engine
{
    public static Texture2D? _pixel;
    public static GraphicsDevice? _graphicsDevice;
    public static Game? _game;

    public static void Initialize(Game game, GraphicsDevice g)
    {
        _game = game;
        _graphicsDevice = g;

        // Create 1x1 white texture
        _pixel = new Texture2D(_graphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }


    public static void DrawLine(this SpriteBatch spriteBatch, Vector2 point1, Vector2 point2, Color color, float thickness = 1f)
    {
        Vector2 direction = point2 - point1;
        float length = direction.Length();
        float angle = (float)Math.Atan2(direction.Y, direction.X);

        spriteBatch.Draw(
            _pixel,       // Texture
            point1,            // Position
            null,              // Source rectangle
            color,             // Tint
            angle,             // Rotation
            Vector2.Zero,      // Origin
            new Vector2(length, thickness), // Scale
            SpriteEffects.None,
            0);
    }

    public static void DrawCircle(this SpriteBatch spriteBatch, Vector2D center, float radius, Color color, float thickness = 1f, int divisions = 32)
    {
        if (divisions < 3) divisions = 3; // At least a triangle

        float angleStep = MathF.Tau / divisions; // Tau = 2π
        Vector2D prevPoint = center + new Vector2D(Math.Cos(0), Math.Sin(0)) * radius;

        for (int i = 1; i <= divisions; i++)
        {
            double angle = i * angleStep;
            Vector2D nextPoint = center + new Vector2D(Math.Cos(angle), Math.Sin(angle)) * radius;
            DrawLine(spriteBatch, prevPoint.v, nextPoint.v, color, thickness);
            prevPoint = nextPoint;
        }
    }

    /// <summary>
    /// Disposes resources used by Draw.
    /// </summary>
    public static void Dispose()
    {
        _pixel?.Dispose();
        _pixel = null;
    }
}

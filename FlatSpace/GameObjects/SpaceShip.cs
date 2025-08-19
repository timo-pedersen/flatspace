using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Graphics;

namespace FlatSpace.GameObjects
{
    public class Spaceship
    {
        public Vector2 Position;
        public Vector2 Velocity;
        public float Rotation; // Radians

        private const float ThrustForce = 0.1f;
        private const float RotationSpeed = 0.05f;
        private const float Drag = 0.99f; // Slight slowdown

        public Spaceship(Vector2 startPosition)
        {
            Position = startPosition;
            Velocity = Vector2.Zero;
            Rotation = 0f;
        }

        public void Update(GameTime gameTime)
        {
            var kb = Keyboard.GetState();

            // Rotation
            if (kb.IsKeyDown(Keys.A))
                Rotation -= RotationSpeed;
            if (kb.IsKeyDown(Keys.D))
                Rotation += RotationSpeed;

            // Thrust
            if (kb.IsKeyDown(Keys.W))
            {
                Vector2 forward = new((float)Math.Cos(Rotation), (float)Math.Sin(Rotation));
                Velocity += forward * ThrustForce;
            }

            // Apply drag (optional)
            Velocity *= Drag;

            // Update position
            Position += Velocity;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            // Triangle ship pointing in direction of rotation
            float size = 10f;

            Vector2 tip = Position + new Vector2((float)Math.Cos(Rotation), (float)Math.Sin(Rotation)) * size;
            Vector2 left = Position + new Vector2((float)Math.Cos(Rotation + MathF.PI * 0.75f), (float)Math.Sin(Rotation + MathF.PI * 0.75f)) * size * 0.7f;
            Vector2 right = Position + new Vector2((float)Math.Cos(Rotation - MathF.PI * 0.75f), (float)Math.Sin(Rotation - MathF.PI * 0.75f)) * size * 0.7f;

            spriteBatch.DrawLine(tip, left, Color.White, 2f);
            spriteBatch.DrawLine(left, right, Color.White, 2f);
            spriteBatch.DrawLine(right, tip, Color.White, 2f);
        }
    }
}
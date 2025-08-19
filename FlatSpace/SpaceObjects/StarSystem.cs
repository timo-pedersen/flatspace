using Microsoft.Xna.Framework.Graphics;

namespace FlatSpace.SpaceObjects;

public class StarSystem
{
    public string Name { get; set; }
    public List<Star> Stars { get; set; } = new();

    /// <summary>
    /// The barycenter (center of mass) position around which stars orbit
    /// </summary>
    public Vector2D Barycenter { get; set; } = Vector2D.Zero;

    /// <summary>
    /// Total mass of all stars in the system (used for orbital calculations)
    /// </summary>
    public double TotalMass => Stars.Sum(s => s.Mass);

    public void Update(DateTime currentTime)
    {
        // Update all star positions based on their orbits around the barycenter
        foreach (var star in Stars)
        {
            star.UpdateOrbitPosition(currentTime);
        }
    }

    public void Draw(SpriteBatch sb, Vector2D playerPos, double zoom)
    {
        // Draw all stars in the system
        foreach (var star in Stars)
        {
            star.Draw(sb, playerPos, zoom);
        }
    }

    /// <summary>
    /// Calculates and sets the barycenter based on star masses and positions
    /// </summary>
    public void UpdateBarycenter()
    {
        if (Stars.Count == 0) return;

        if (Stars.Count == 1)
        {
            Barycenter = Stars[0].Position;
            return;
        }

        double totalMass = TotalMass;
        if (totalMass == 0) return;

        Vector2D weightedSum = Vector2D.Zero;
        foreach (var star in Stars)
        {
            weightedSum = new Vector2D(
                weightedSum.X + star.Position.X * star.Mass,
                weightedSum.Y + star.Position.Y * star.Mass
            );
        }

        Barycenter = new Vector2D(
            weightedSum.X / totalMass,
            weightedSum.Y / totalMass
        );
    }
}
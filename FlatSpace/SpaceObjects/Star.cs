using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlatSpace.SpaceObjects;

public class Star : OrbitingObject
{
    public string StarClass { get; set; }
    public List<Planet> Planets { get; set; } = new();

    /// <summary>
    /// Reference to the parent star system for barycenter calculations
    /// </summary>
    public StarSystem ParentSystem { get; set; }

    /// <summary>
    /// Surface temperature in Kelvin
    /// </summary>
    public double SurfaceTemperature { get; set; }

    /// <summary>
    /// Luminosity in watts
    /// </summary>
    public double Luminosity { get; set; }

    public override void Draw(SpriteBatch sb, Vector2D playerPos, double zoom)
    {
        // Update orbital position if this star orbits around a barycenter
        if (ParentSystem != null && HasOrbit)
        {
            UpdateOrbitPosition(DateTime.Now);
        }

        var screenPos = Position - playerPos;

        // Draw orbit path around barycenter if applicable
        if (ParentSystem != null && HasOrbit && ParentSystem.Stars.Count > 1)
        {
            var barycenterScreenPos = ParentSystem.Barycenter - playerPos;
            DrawOrbit(sb, barycenterScreenPos, zoom);
        }

        // Draw the star itself
        DrawCircle(sb, screenPos, zoom);

        // Draw planets (they orbit around this star's position)
        foreach (var planet in Planets)
        {
            planet.Draw(sb, playerPos, zoom);
        }
    }

    /// <summary>
    /// Sets up orbital parameters for this star around the system barycenter
    /// </summary>
    /// <param name="orbitRadius">Distance from barycenter</param>
    /// <param name="orbitSpeed">Orbital speed in radians per second</param>
    /// <param name="startAngle">Initial orbital angle</param>
    public void SetOrbit(double orbitRadius, double orbitSpeed, double startAngle = 0)
    {
        OrbitRadius = orbitRadius;
        OrbitSpeed = orbitSpeed;
        OrbitStartAngle = startAngle;
    }

    /// <summary>
    /// Updates the star's position based on its orbit around the barycenter
    /// </summary>
    /// <param name="currentTime">Current game time</param>
    public override void UpdateOrbitPosition(DateTime time)
    {
        if (ParentSystem == null || !HasOrbit) return;

        OrbitAngle = (time - Constants.OrbitStartTime).TotalSeconds * OrbitSpeed + OrbitStartAngle;

        var orbitOffset = new Vector2D(
            Math.Cos(OrbitAngle) * OrbitRadius,
            Math.Sin(OrbitAngle) * OrbitRadius
        );

        Position = ParentSystem.Barycenter + orbitOffset;
    }

    /// <summary>
    /// True if this star has orbital parameters set
    /// </summary>
    private bool HasOrbit => OrbitRadius > 0 && OrbitSpeed != 0;

    /// <summary>
    /// Calculates surface temperature using stellar classification and size
    /// </summary>
    /// <param name="starClass">Stellar classification (O, B, A, F, G, K, M)</param>
    /// <param name="radiusInSolarRadii">Star radius in solar radii</param>
    /// <param name="massInSolarMasses">Star mass in solar masses (optional, for more accurate calculation)</param>
    /// <returns>Surface temperature in Kelvin</returns>
    public double CalculateSurfaceTemperature(string starClass, double radiusInSolarRadii, double massInSolarMasses = 1.0)
    {
        // Method 1: Use stellar classification baseline
        if (Constants.StarClassTemperatures.TryGetValue(starClass.ToUpper(), out var tempRange))
        {
            double baseTemp = tempRange.Typical;
            
            // Adjust for size - smaller stars tend to be cooler, larger ones hotter
            // This is a simplified model; real stellar physics is more complex
            double sizeAdjustment = Math.Pow(massInSolarMasses / Math.Pow(radiusInSolarRadii, 2), 0.25);
            
            SurfaceTemperature = baseTemp * sizeAdjustment;
            return SurfaceTemperature;
        }

        // Fallback: Use main sequence relationship
        return CalculateTemperatureFromMassRadius(massInSolarMasses, radiusInSolarRadii);
    }

    /// <summary>
    /// Calculates surface temperature using Stefan-Boltzmann law and mass-luminosity relation
    /// </summary>
    /// <param name="massInSolarMasses">Star mass in solar masses</param>
    /// <param name="radiusInSolarRadii">Star radius in solar radii</param>
    /// <returns>Surface temperature in Kelvin</returns>
    public double CalculateTemperatureFromMassRadius(double massInSolarMasses, double radiusInSolarRadii)
    {
        // Estimate luminosity using mass-luminosity relation: L ∝ M^3.5 (for main sequence stars)
        double luminosityRatio = Math.Pow(massInSolarMasses, 3.5);
        Luminosity = luminosityRatio * Constants.SolarLuminosity;

        // Use Stefan-Boltzmann law: L = 4πR²σT⁴
        // Solving for T: T = (L / (4πR²σ))^(1/4)
        double radiusInMeters = radiusInSolarRadii * Constants.SolarRadius;
        double surfaceArea = 4 * Math.PI * radiusInMeters * radiusInMeters;
        
        SurfaceTemperature = Math.Pow(
            Luminosity / (surfaceArea * Constants.StefanBoltzmannConstant), 
            0.25
        );

        return SurfaceTemperature;
    }

    /// <summary>
    /// Gets the color of the star based on its surface temperature
    /// </summary>
    /// <returns>Color representing the star's temperature</returns>
    public Color GetStarColorFromTemperature()
    {
        return SurfaceTemperature switch
        {
            >= 30000 => Color.LightBlue,      // O-type: Blue
            >= 10000 => Color.Blue,           // B-type: Blue-white
            >= 7500 => Color.White,           // A-type: White
            >= 6000 => Color.LightYellow,     // F-type: Yellow-white
            >= 5200 => Color.Yellow,          // G-type: Yellow (like our Sun)
            >= 3700 => Color.Orange,          // K-type: Orange
            _ => Color.Red                    // M-type: Red
        };
    }

    /// <summary>
    /// Initializes star properties based on class and size
    /// </summary>
    /// <param name="starClass">Stellar classification</param>
    /// <param name="radiusInSolarRadii">Radius in solar radii</param>
    /// <param name="massInSolarMasses">Mass in solar masses</param>
    public void InitializeProperties(string starClass, double radiusInSolarRadii, double massInSolarMasses)
    {
        StarClass = starClass;
        Radius = radiusInSolarRadii * Constants.SolarRadius;
        Mass = massInSolarMasses * Constants.SolarMass;
        
        SurfaceTemperature = CalculateSurfaceTemperature(starClass, radiusInSolarRadii, massInSolarMasses);
        Color = GetStarColorFromTemperature();
    }
}
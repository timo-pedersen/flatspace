using FlatSpace.SpaceObjects;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace FlatSpace.Factories;

/// <summary>
/// Factory class for creating stellar objects and star systems
/// </summary>
public static class StellarFactory
{
    /// <summary>
    /// Creates all default star systems for the game
    /// </summary>
    /// <returns>List of star systems</returns>
    public static List<StarSystem> CreateDefaultStarSystems()
    {
        var starSystems = new List<StarSystem>();

        // Create Sol System (our solar system)
        starSystems.Add(CreateSolSystem());

        // Create Alpha Centauri (binary star system)
        starSystems.Add(CreateAlphaCentauriSystem());

        // Create Betelgeuse (red supergiant)
        starSystems.Add(CreateBetelgeuseSystem());

        // Create Sirius (binary with white dwarf)
        starSystems.Add(CreateSiriusSystem());

        return starSystems;
    }

    /// <summary>
    /// Creates the Sol system (our solar system)
    /// </summary>
    /// <returns>Sol star system</returns>
    public static StarSystem CreateSolSystem()
    {
        var solSystem = new StarSystem { Name = "Sol System" };

        // Create our Sun
        var sun = CreateStar("Sol", "G", 1.0, 1.0, new Vector2D(0, 0), solSystem);

        // Add planets to the sun
        sun.Planets.Add(CreateEarth(sun));
        sun.Planets.Add(CreateMars(sun));

        solSystem.Stars.Add(sun);
        solSystem.UpdateBarycenter();

        return solSystem;
    }

    /// <summary>
    /// Creates the Alpha Centauri binary star system
    /// </summary>
    /// <returns>Alpha Centauri star system</returns>
    public static StarSystem CreateAlphaCentauriSystem()
    {
        var system = new StarSystem { Name = "Alpha Centauri" };

        // Alpha Centauri A
        var starA = CreateStar("Alpha Centauri A", "G", 1.2, 1.1, 
            new Vector2D(4.37e16 - 2000000000, 0), system);

        // Alpha Centauri B  
        var starB = CreateStar("Alpha Centauri B", "K", 0.9, 0.9, 
            new Vector2D(4.37e16 + 2000000000, 0), system);

        system.Stars.Add(starA);
        system.Stars.Add(starB);
        system.UpdateBarycenter();

        // Set up orbital motion around barycenter
        starA.SetOrbit(2000000000, 2 * Math.PI / (80 * 365.25 * 24 * 3600), 0); // 80 year orbit
        starB.SetOrbit(2000000000, 2 * Math.PI / (80 * 365.25 * 24 * 3600), Math.PI); // Opposite side

        return system;
    }

    /// <summary>
    /// Creates the Betelgeuse system (red supergiant)
    /// </summary>
    /// <returns>Betelgeuse star system</returns>
    public static StarSystem CreateBetelgeuseSystem()
    {
        var system = new StarSystem { Name = "Betelgeuse System" };

        // Betelgeuse - red supergiant
        var betelgeuse = CreateStar("Betelgeuse", "M", 650, 15, 
            new Vector2D(0, 6.43e18), system); // ~680 light years away

        system.Stars.Add(betelgeuse);
        system.UpdateBarycenter();

        return system;
    }

    /// <summary>
    /// Creates the Sirius binary system (main sequence + white dwarf)
    /// </summary>
    /// <returns>Sirius star system</returns>
    public static StarSystem CreateSiriusSystem()
    {
        var system = new StarSystem { Name = "Sirius System" };

        // Sirius A - main sequence A-type star
        var siriusA = CreateStar("Sirius A", "A", 1.7, 2.0, 
            new Vector2D(8.1e16 - 1000000000, 1e17), system); // ~8.6 light years away

        // Sirius B - white dwarf (simulate as very hot, small star)
        var siriusB = CreateStar("Sirius B", "A", 0.008, 1.0, 
            new Vector2D(8.1e16 + 1000000000, 1e17), system);
        
        // Manually override white dwarf properties
        siriusB.SurfaceTemperature = 25000; // Very hot
        siriusB.Color = Color.White;

        system.Stars.Add(siriusA);
        system.Stars.Add(siriusB);
        system.UpdateBarycenter();

        // Set up 50-year orbit
        siriusA.SetOrbit(1000000000, 2 * Math.PI / (50 * 365.25 * 24 * 3600), 0);
        siriusB.SetOrbit(1000000000, 2 * Math.PI / (50 * 365.25 * 24 * 3600), Math.PI);

        return system;
    }

    /// <summary>
    /// Creates a star with the specified properties
    /// </summary>
    /// <param name="name">Star name</param>
    /// <param name="starClass">Stellar classification (O, B, A, F, G, K, M)</param>
    /// <param name="radiusInSolarRadii">Radius in solar radii</param>
    /// <param name="massInSolarMasses">Mass in solar masses</param>
    /// <param name="position">Position in space</param>
    /// <param name="parentSystem">Parent star system</param>
    /// <returns>Configured star</returns>
    public static Star CreateStar(string name, string starClass, double radiusInSolarRadii, 
        double massInSolarMasses, Vector2D position, StarSystem parentSystem)
    {
        var star = new Star();
        star.InitializeProperties(starClass, radiusInSolarRadii, massInSolarMasses);
        star.Name = name;
        star.Position = position;
        star.ParentSystem = parentSystem;
        
        return star;
    }

    /// <summary>
    /// Creates Earth with realistic properties
    /// </summary>
    /// <param name="parent">Parent star (Sun)</param>
    /// <returns>Earth planet</returns>
    public static Planet CreateEarth(Star parent)
    {
        return new Planet
        {
            Name = "Earth",
            Radius = 6371000, // Earth radius in meters
            Color = Color.Blue,
            OrbitRadius = 149597870700, // 1 AU in meters
            OrbitSpeed = 2 * Math.PI / (365.25 * 24 * 3600), // radians per second
            Parent = parent,
            Mass = 5.972e24 // Earth mass in kg
        };
    }

    /// <summary>
    /// Creates Mars with realistic properties
    /// </summary>
    /// <param name="parent">Parent star (Sun)</param>
    /// <returns>Mars planet</returns>
    public static Planet CreateMars(Star parent)
    {
        return new Planet
        {
            Name = "Mars", 
            Radius = 3389500, // Mars radius in meters
            Color = Color.Red,
            OrbitRadius = 227939366000, // 1.52 AU in meters
            OrbitSpeed = 2 * Math.PI / (687 * 24 * 3600), // Mars year in seconds
            Parent = parent,
            Mass = 6.39e23 // Mars mass in kg
        };
    }

    /// <summary>
    /// Creates a custom star system with the given parameters
    /// </summary>
    /// <param name="systemName">Name of the star system</param>
    /// <param name="stars">List of star configurations</param>
    /// <returns>Custom star system</returns>
    public static StarSystem CreateCustomStarSystem(string systemName, List<StarConfig> stars)
    {
        var system = new StarSystem { Name = systemName };

        foreach (var starConfig in stars)
        {
            var star = CreateStar(starConfig.Name, starConfig.StarClass, 
                starConfig.RadiusInSolarRadii, starConfig.MassInSolarMasses, 
                starConfig.Position, system);
            
            if (starConfig.OrbitRadius > 0)
            {
                star.SetOrbit(starConfig.OrbitRadius, starConfig.OrbitSpeed, starConfig.OrbitStartAngle);
            }

            system.Stars.Add(star);
        }

        system.UpdateBarycenter();
        return system;
    }
}

/// <summary>
/// Configuration class for creating custom stars
/// </summary>
public class StarConfig
{
    public string Name { get; set; } = "";
    public string StarClass { get; set; } = "G";
    public double RadiusInSolarRadii { get; set; } = 1.0;
    public double MassInSolarMasses { get; set; } = 1.0;
    public Vector2D Position { get; set; } = Vector2D.Zero;
    public double OrbitRadius { get; set; } = 0;
    public double OrbitSpeed { get; set; } = 0;
    public double OrbitStartAngle { get; set; } = 0;
}
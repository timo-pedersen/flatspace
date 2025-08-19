using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlatSpace;

public static class Constants
{
    public static DateTime OrbitStartTime = new DateTime(2025, 08, 06, 15, 23, 4, DateTimeKind.Utc); // Start of the orbit simulation
    public static double TwoPi => Math.PI * 2; // Constant for 2 * Pi, useful for orbit calculations

    // Stellar Constants
    public static double SolarMass = 1.989e30; // kg
    public static double SolarRadius = 6.96e8; // meters
    public static double SolarLuminosity = 3.828e26; // watts
    public static double SolarTemperature = 5778; // Kelvin
    
    // Stefan-Boltzmann constant
    public static double StefanBoltzmannConstant = 5.670374419e-8; // W⋅m⁻²⋅K⁻⁴
    
    // Stellar classification temperature ranges (Kelvin)
    public static Dictionary<string, (double Min, double Max, double Typical)> StarClassTemperatures = new()
    {
        { "O", (30000, 60000, 45000) },  // Blue supergiants
        { "B", (10000, 30000, 20000) },  // Blue-white giants
        { "A", (7500, 10000, 8750) },    // White stars
        { "F", (6000, 7500, 6750) },     // Yellow-white stars
        { "G", (5200, 6000, 5600) },     // Yellow stars (like our Sun)
        { "K", (3700, 5200, 4450) },     // Orange stars
        { "M", (2400, 3700, 3050) }      // Red dwarfs
    };
}

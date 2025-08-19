using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlatSpace.SpaceObjects;

public interface IFixedOrbitThing : IThingInSpace
{
    public double OrbitRadius { get; set; }
    public double OrbitStartAngle { get; set; } // in radians
    public double OrbitSpeed { get; set; } // radians per second
    public double OrbitAngle => (((DateTime.UtcNow - Constants.OrbitStartTime).TotalSeconds * OrbitSpeed) + OrbitStartAngle) % Constants.TwoPi;
    IFixedOrbitThing Parent { get; } // the thing this orbits around

    new Vector2D Position => Parent == null
        ? Vector2D.Zero
        : Parent.Position + new Vector2D(
            Math.Cos(OrbitAngle) * OrbitRadius,
            Math.Sin(OrbitAngle) * OrbitRadius);
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace FlatSpace.SpaceObjects;

public interface IBigRoundThing : IThingInSpace
{
    int Divisions { get; set; } // for drawing the circle with lines
    Color Color { get; set; } // color of the circle
    float Thickness { get; set; } // thickness of the circle line
    double Radius { get; set; }

    
}
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlatSpace.SpaceObjects
{
    public interface IThingInSpace
    {
        string Name { get; }
        double Mass { get; } // in kg
        Vector2D Position { get; set; } // position in space

        public void Draw(SpriteBatch sb, Vector2D playerPos, double zoom);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPOCP.Shape
{
    public class Retangle : IShape
    {
        public double Width { get; set; }
        public double Height { get; set; }
        public Retangle(double w, double h)
        {
            Width = w;
            Height = h;
        }
        public double Area()
        {
            return Width * Height;
        }
    }
}

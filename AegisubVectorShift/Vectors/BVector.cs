using AegisubVectorShift.Interfaces;
using System.Drawing;

namespace AegisubVectorShift.Vectors
{
    internal class BVector : IVector//Cubic Bezier Curve To
    {
        public required Point Point1 { get; set; }
        public required Point Point2 { get; set; }
        public required Point Point3 { get; set; }

        public void Shift(Size size)
        {
            Point1 += size;
            Point2 += size;
            Point3 += size;
        }
        public IEnumerable<string> GetVectorData()
        {
            yield return "b";

            yield return Point1.X.ToString();
            yield return Point1.Y.ToString();

            yield return Point2.X.ToString();
            yield return Point2.Y.ToString();

            yield return Point3.X.ToString();
            yield return Point3.Y.ToString();
        }
    }
}

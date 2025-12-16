using AegisubVectorShift.Interfaces;
using System.Drawing;
using System.Reflection;

namespace AegisubVectorShift.Vectors
{
    internal class MVector : IVector//Move To
    {
        public required Point Point { get; set; }
        public void Shift(Size size)
        {
            Point += size;
        }
        public IEnumerable<string> GetVectorData()
        {
            yield return "m";

            yield return Point.X.ToString();
            yield return Point.Y.ToString();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AegisubVectorShift.Interfaces
{
    public interface IVector
    {
        /// <summary>
        /// add size to points
        /// </summary>
        /// <param name="size"></param>
        void Shift(Size size);
        IEnumerable<string> GetVectorData();
    }
}

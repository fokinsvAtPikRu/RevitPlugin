using Autodesk.Revit.DB;
using Iter3Task8.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Iter3Task8.Abstraction
{
    public interface ICalculatorWallInfo
    {
        WallInfo GetWallInfo(Wall wall, double limit);
    }
}

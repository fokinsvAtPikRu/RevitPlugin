using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Iter3Task8.Models
{
    public class WallInfo
    {
        public string Name { get; set; }
        public string TypeWall {get; set;}
        public double Length { get; set; }
        public double Height { get; set; }
        public double Thickness { get; set; }
        public double Volume { get; set; }
        public double Area { get; set; }
        public bool IsCorrect { get; set; }

    }
}

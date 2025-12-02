using Autodesk.Revit.DB;
using Iter3Task8.Abstraction;
using Iter3Task8.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Iter3Task8.Services
{
    public class CalculatorWallInfo : ICalculatorWallInfo
    {
        public WallInfo GetWallInfo(Wall wall, double limit) => new WallInfo()
        {            
            Name = wall.Name,
            TypeWall = GetWallTypeId(wall),
            Length = GetWallLength(wall),
            Height = GetWallHeight(wall),
            Thickness = GetWallThikness(wall),
            Volume = GetWallVolume(wall),
            Area = GetWallArea(wall),
            IsCorrect = WallIsCorrect(wall, limit)
        };        

        private string GetWallTypeId(Wall wall) => wall.WallType.Name;

        private double GetWallLength(Wall wall)

        {
            double length = wall.get_Parameter(BuiltInParameter.CURVE_ELEM_LENGTH).AsDouble();
            return UnitUtils.ConvertFromInternalUnits(length, DisplayUnitType.DUT_MILLIMETERS);
        }
        private double GetWallHeight(Wall wall)
        {
            double height = wall.get_Parameter(BuiltInParameter.WALL_USER_HEIGHT_PARAM).AsDouble();
            return UnitUtils.ConvertFromInternalUnits(height, DisplayUnitType.DUT_MILLIMETERS);
        }
        private double GetWallThikness(Wall wall)
        {
            double thickness = wall.WallType.Width;
            return UnitUtils.ConvertFromInternalUnits(thickness, DisplayUnitType.DUT_MILLIMETERS);
        }
        private double GetWallVolume(Wall wall)
        {
            Options options = new Options();
            double volume = wall.get_Geometry(options)
                .Where(g => g is Solid)
                .OfType<Solid>()
                .Select(s => s.Volume)
                .Sum();
            return UnitUtils.ConvertFromInternalUnits(volume, DisplayUnitType.DUT_CUBIC_METERS);
        }
        private double GetWallArea(Wall wall)
        {
            Options options = new Options();
            double area = wall.get_Geometry(options)
                .Where(g => g is Solid)
                .OfType<Solid>()
                .Select(s => s.Faces)
                .SelectMany(f => f.Cast<Face>())
                .Select(f => f.Area)
                .Sum();
            return UnitUtils.ConvertFromInternalUnits(area, DisplayUnitType.DUT_CUBIC_METERS);
        }
        private bool WallIsCorrect(Wall wall, double limit) =>
            GetWallThikness(wall) <= limit;       

    }
}


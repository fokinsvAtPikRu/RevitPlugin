using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Iter3Task9.Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using static Iter3Task9.ViewModels.MainWindowViewModel;

namespace Iter3Task9.Services
{
    public class SectionService : ISectionService
    {
        private readonly ExternalCommandData _commandData;

        public SectionService(ExternalCommandData commData)
        {
            _commandData = commData;            
        }

        public bool CreateSetion(FamilyInstance element, 
            double offsetX, 
            double offsetY, 
            double offsetZ, 
            string sectionName, 
            ViewDirection viewDirection)
        {
            var doc = _commandData.Application.ActiveUIDocument.Document;
            var uidoc = _commandData.Application.ActiveUIDocument as UIDocument;

            offsetX = UnitUtils.ConvertToInternalUnits(offsetX, DisplayUnitType.DUT_MILLIMETERS);
            offsetY = UnitUtils.ConvertToInternalUnits(offsetY, DisplayUnitType.DUT_MILLIMETERS);
            offsetZ = UnitUtils.ConvertToInternalUnits(offsetZ, DisplayUnitType.DUT_MILLIMETERS);


            // ищем центр элемента
            var bbox = element.get_BoundingBox(null);
            var center = (bbox.Max + bbox.Min) / 2;


            // поворачиваем оси
            Transform transform = element.GetTransform();
            transform.Origin = center;
            Transform rotatedTransfom = RotateAxes(transform, viewDirection);

            // новый BoudingBox
            var sectionBox = new BoundingBoxXYZ();
            sectionBox.Transform = rotatedTransfom;

            // находим мин макс BoundingBox в новых координатах
            var corners = GetBoundingBoxCorners(bbox)
                .Select(c => rotatedTransfom.Inverse.OfPoint(c))
                .ToList();
            var minCorner = new XYZ(
                corners.Min(p => p.X),
                corners.Min(p => p.Y),
                corners.Min(p => p.Z));
            var minCornerOffset = new XYZ(
                minCorner.X - offsetX,
                minCorner.Y - offsetY,
                minCorner.Z - offsetZ);
            sectionBox.Min = minCornerOffset;
            var maxCorner = new XYZ(
                corners.Max(p => p.X),
                corners.Max(p => p.Y),
                corners.Max(p => p.Z));
            var maxCornerOffset = new XYZ(
                maxCorner.X + offsetX,
                maxCorner.Y + offsetY,
                maxCorner.Z + offsetZ);
            sectionBox.Max = maxCornerOffset;

            var viewType = new FilteredElementCollector(doc)
                .OfClass(typeof(ViewFamilyType))
                .OfType<ViewFamilyType>()
                .FirstOrDefault(x => x.ViewFamily == ViewFamily.Section);
            if (viewType == null)
                return false;
            try
            {
                using (var transaction = new Transaction(doc, "Создание разреза"))
                {
                    transaction.Start();
                    var viewSection = ViewSection.CreateSection(doc, viewType.Id, sectionBox);
                    viewSection.Name = sectionName;                 
                    transaction.Commit();
                }                
            }
            catch (Exception ex)
            {
                return false;
            }
            return true;
        }
        private Transform RotateAxes(Transform startTransform, ViewDirection viewDirection)
        {
            Transform resultTransform = Transform.CreateTranslation(XYZ.Zero);
            resultTransform.Origin = startTransform.Origin;
            switch (viewDirection)
            {
                case ViewDirection.XY:
                    resultTransform.BasisY = startTransform.BasisY.Normalize();
                    resultTransform.BasisZ = -startTransform.BasisZ.Normalize();
                    resultTransform.BasisX = resultTransform.BasisY.CrossProduct(resultTransform.BasisZ).Normalize();
                    break;
                case ViewDirection.XZ:
                    resultTransform.BasisZ = startTransform.BasisY.Normalize();
                    resultTransform.BasisY = startTransform.BasisZ.Normalize();
                    resultTransform.BasisX = resultTransform.BasisY.CrossProduct(resultTransform.BasisZ).Normalize();
                    break;
                case ViewDirection.YZ:
                    resultTransform.BasisZ = startTransform.BasisX.Normalize();
                    resultTransform.BasisY = startTransform.BasisZ.Normalize();
                    resultTransform.BasisX = resultTransform.BasisY.CrossProduct(resultTransform.BasisZ).Normalize();
                    break;
            }
            return resultTransform;
        }
        private List<XYZ> GetBoundingBoxCorners(BoundingBoxXYZ bbox)
        {
            return new List<XYZ>()
            {
                new XYZ(bbox.Min.X, bbox.Min.Y, bbox.Min.Z), // Левый-передний-нижний
                new XYZ(bbox.Max.X, bbox.Min.Y, bbox.Min.Z), // Правый-передний-нижний
                new XYZ(bbox.Min.X, bbox.Max.Y, bbox.Min.Z), // Левый-задний-нижний
                new XYZ(bbox.Max.X, bbox.Max.Y, bbox.Min.Z), // Правый-задний-нижний
                new XYZ(bbox.Min.X, bbox.Min.Y, bbox.Max.Z), // Левый-передний-верхний
                new XYZ(bbox.Max.X, bbox.Min.Y, bbox.Max.Z), // Правый-передний-верхний
                new XYZ(bbox.Min.X, bbox.Max.Y, bbox.Max.Z), // Левый-задний-верхний
                new XYZ(bbox.Max.X, bbox.Max.Y, bbox.Max.Z)  // Правый-задний-верхний
            };
        }

    }
}

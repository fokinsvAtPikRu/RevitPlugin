using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using Iter3Task8.Abstraction;

namespace Iter3Task8.Services
{
    public class SelectionWallService : ISelectionWallService
    {
        private readonly ExternalCommandData _commandData;

        public SelectionWallService(ExternalCommandData commandData)
        {
            _commandData = commandData;
        }


        public Wall PickWall()
        {
            try
            {
                Reference reference = _commandData.Application.ActiveUIDocument.Selection.PickObject(ObjectType.Element, new WallSelectionFilter());
                Wall wall = _commandData.Application.ActiveUIDocument.Document.GetElement(reference) as Wall;
                return wall;
            }
            catch
            {
                return null;
            }
        }

    }
}

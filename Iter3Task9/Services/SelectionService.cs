using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;
using CommunityToolkit.Mvvm.DependencyInjection;
using Iter3Task9.Abstraction;
using static Iter3Task9.ViewModels.MainWindowViewModel;

namespace Iter3Task9.Services
{

    public class SelectionService : ISelectionService
    {
        private readonly ExternalCommandData _commandData;

        public SelectionService(ExternalCommandData commandData)
        {
            _commandData = commandData;
        }

        public bool CreateSetion(FamilyInstance element, double offsetX, double offsetY, double offsetZ, string sectionName)
        {
            throw new System.NotImplementedException();
        }

        public FamilyInstance PickElement()
        {
            try
            {
                Reference reference = _commandData.Application.ActiveUIDocument.Selection.PickObject(ObjectType.Element, new FamilyInstanceSelectionFilter(),"Выберите элемент");
                FamilyInstance element = _commandData.Application.ActiveUIDocument.Document.GetElement(reference) as FamilyInstance;
                return element;
            }
            catch
            {
                return null;
            }
        }

    }
}

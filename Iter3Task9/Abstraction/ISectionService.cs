using Autodesk.Revit.DB;
using static Iter3Task9.ViewModels.MainWindowViewModel;

namespace Iter3Task9.Abstraction
{
    public interface ISectionService
    {
        bool CreateSetion(FamilyInstance element, 
            double offsetX, 
            double offsetY, 
            double offsetZ, 
            string sectionName, 
            ViewDirection viewDirection);
        
    }
}

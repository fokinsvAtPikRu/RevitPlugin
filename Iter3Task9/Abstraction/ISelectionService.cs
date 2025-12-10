using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Iter3Task9.Abstraction
{
    public interface ISelectionService
    {
        FamilyInstance PickElement();
    }
}

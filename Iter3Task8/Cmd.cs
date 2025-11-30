using Microsoft.Extensions.DependencyInjection;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Iter3Task8.Services;
using Iter3Task8.ViewModels;
using Iter3Task8.Views;
using Iter3Task8.Abstraction;

namespace Iter3Task8
{
    [Transaction(TransactionMode.Manual)]
    class Cmd : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            ServiceCollection services = new ServiceCollection();
            services.AddSingleton<ExternalCommandData>(commandData);
            services.AddSingleton<ISelectionWallService, SelectionWallService>();
            services.AddSingleton<ICalculatorWallInfo, CalculatorWallInfo>();
            services.AddSingleton<MainWindowViewModel, MainWindowViewModel>();
            services.AddSingleton<MainWindow1, MainWindow1>();
            var provider=services.BuildServiceProvider();

            var mainWindow1=provider.GetService<MainWindow1>();            
            
            mainWindow1.Show();
            return Result.Succeeded;
        }
    }
}

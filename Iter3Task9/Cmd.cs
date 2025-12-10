using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Iter3Task9.Abstraction;
using Iter3Task9.Services;
using Microsoft.Extensions.DependencyInjection;
using Iter3Task9.ViewModels;
using Iter3Task9.Views;

namespace Iter3Task9
{
    [Transaction(TransactionMode.Manual)]
    public class Cmd : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {            
            ServiceCollection services = new ServiceCollection();
            services.AddSingleton<ExternalCommandData>(commandData);
            services.AddSingleton<RevitTask>(new RevitTask());
            services.AddSingleton<ISelectionService,SelectionService>();
            services.AddSingleton<ISectionService,SectionService>();
            services.AddSingleton<MainWindowViewModel, MainWindowViewModel>();
            services.AddSingleton<MainWindow, MainWindow>();
            var provider=services.BuildServiceProvider();

            var mainWindow=provider.GetRequiredService<MainWindow>();

            mainWindow.Show();

            return Result.Succeeded;
        }
    }
}

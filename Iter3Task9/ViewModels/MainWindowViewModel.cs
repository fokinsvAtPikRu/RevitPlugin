using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Iter3Task9.Abstraction;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Iter3Task9.ViewModels
{
    public class MainWindowViewModel : ObservableObject
    {
        public enum ViewDirection
        {
            XY,
            XZ,
            YZ
        }
        private readonly RevitTask _revitTask;
        private readonly ISelectionService _selectionService;
        private readonly ISectionService _sectionService;
        private string _sectionName = "Разрез";
        private double _offsetX = 100;
        private double _offsetY = 100;
        private double _offsetZ = 100;
        private ViewDirection _cuttingPlane;
        public MainWindowViewModel(
            RevitTask revitTask,
            ISelectionService selectionService,
            ISectionService sectionService)
        {
            _revitTask = revitTask;
            CreateSectionCommand = new AsyncRelayCommand(OnCreateSectionCommandExecute);
            _selectionService = selectionService;
            _sectionService = sectionService;
        }

        public string SectionName
        {
            get => _sectionName;
            set => SetProperty(ref _sectionName, value);
        }

        public double OffsetX
        {
            get => _offsetX;
            set => SetProperty(ref _offsetX, value);
        }
        public double OffsetY
        {
            get => _offsetY;
            set => SetProperty(ref _offsetY, value);
        }
        public double OffsetZ
        {
            get => _offsetZ;
            set => SetProperty(ref _offsetZ, value);
        }

        public ViewDirection CuttingPlane
        {
            get => _cuttingPlane;
            set => SetProperty(ref _cuttingPlane, value);
        }

        public AsyncRelayCommand CreateSectionCommand { get; }

        private async Task OnCreateSectionCommandExecute()
        {
            FamilyInstance element = _selectionService.PickElement();

            if (element == null)
                return;

            bool isCreated = await _revitTask.Run<bool>(app=>
                _sectionService.CreateSetion(element, OffsetX, OffsetY, OffsetZ, SectionName, CuttingPlane));
            if (!isCreated)
                TaskDialog.Show("Ошибка", "Что то пошло не так");
            else
                TaskDialog.Show("Успех", "Разрез создан");
        }
    }
}

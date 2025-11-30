using Autodesk.Revit.DB;
using Iter3Task8.Abstraction;
using Iter3Task8.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Iter3Task8.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {        
        public event PropertyChangedEventHandler PropertyChanged;

        private WallInfo _wallInfo;
        private readonly ISelectionWallService _selectionService;
        private readonly ICalculatorWallInfo _calculatorWallInfo;

        public MainWindowViewModel(ISelectionWallService selection,ICalculatorWallInfo calculatorWallInfo)
        {
            CalculateWallInfo = new RelayCommand(OnCalculateWallInfoExecute);
            _selectionService = selection;
            _calculatorWallInfo = calculatorWallInfo;
        }

        public WallInfo WallInfo
        {  
            get { return _wallInfo; } 
            set 
            { 
                _wallInfo = value;
                OnPropertyChanged();
            }
        }
        private double _thicknessLimit = 0.4;
        public double ThicknessLimit
        {
            get { return _thicknessLimit; }
            set
            {
                _thicknessLimit = value;
                OnPropertyChanged();
            }
        }
        private void OnPropertyChanged([CallerMemberName] string propertyName=null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public ICommand CalculateWallInfo { get; }


        

        private void OnCalculateWallInfoExecute(object parameter)
        {            
            Wall wall = _selectionService.PickWall();

            if (wall==null) 
                return;
            
            WallInfo = _calculatorWallInfo.GetWallInfo(wall, ThicknessLimit);
        }

        

    }
}

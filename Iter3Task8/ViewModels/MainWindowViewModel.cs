using Iter3Task8.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Iter3Task8.ViewModels
{
    internal class MainWindowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private WallInfo _wallInfo;
        public WallInfo WallInfo
        {  
            get { return _wallInfo; } 
            set 
            { 
                _wallInfo = value;
                OnPropertyChanged();
            }
        }
        private double _thicknessLimit;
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


        public MainWindowViewModel()
        {
            CalculateWallInfo = new RelayCommand(OnCalculateWallInfoExecute);
        }

        private void OnCalculateWallInfoExecute(object parameter)
        {

        }


    }
}

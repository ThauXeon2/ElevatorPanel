using CommunityToolkit.Mvvm.Input;

namespace ElevatorPanel.ViewModels
{
    public class ElevatorViewModel : ViewModelBase
    {
        private int _currentFloor = 0;
        private string _message = string.Empty;
        public int CurrentFloor { get => _currentFloor; set { _currentFloor = value; OnPropertyChanged(); OnPropertyChanged(nameof(FloorName)); } }
        public string Message { get => _message; set { _message = value; OnPropertyChanged(); } }
        public void MoveUp()
        {
            if (CurrentFloor < 5)
            {
                CurrentFloor++;
                Message = string.Empty;

            }
            else
                Message = "This is the top floor";
        }
        public void MoveDown()
        {
            if (CurrentFloor > 0)
            {
                CurrentFloor--;
                Message = string.Empty;
            }
            else
                Message = "This is the ground floor";
        }
        public RelayCommand UpCommand => new RelayCommand(MoveUp);
        public RelayCommand DownCommand => new RelayCommand(MoveDown);
        public string FloorName => CurrentFloor switch
        {
            0 => "Ground Floor",
            1 => "Floor 1",
            2 => "Floor 2",
            3 => "Floor 3",
            4 => "Floor 4",
            5 => "Top Floor",
            _ => "Unknown Floor"
        };
    }
}

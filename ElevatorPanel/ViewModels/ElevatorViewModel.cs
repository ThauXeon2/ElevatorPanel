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
            if (IsReadyToMove())
            {
                if (CurrentFloor < 5)
                {
                    CurrentFloor++;
                    Message = string.Empty;
                }
                else
                    Message = "This is the top floor";
            }
        }
        public void MoveDown()
        {
            if (IsReadyToMove())
            {
                if (CurrentFloor > 0)
                {
                    CurrentFloor--;
                    Message = string.Empty;
                }
                else
                    Message = "This is the ground floor";
            }
        }
        public RelayCommand UpCommand { get; }
        public RelayCommand DownCommand { get; }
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
        private DoorState _door = DoorState.Closed;
        public DoorState Door { get => _door; set { _door = value; OnPropertyChanged(); OnPropertyChanged(nameof(StatusText)); } }
        public void OpenDoor()
        {
            Door = DoorState.Open;
            Message = string.Empty;
        }
        public void CloseDoor()
        {
            Door = DoorState.Closed;
            Message = string.Empty;
        }
        public RelayCommand OpenDoorCommand { get; }
        public RelayCommand CloseDoorCommand { get; }
        public ElevatorViewModel()
        {
            CurrentFloor = 0;
            Message = string.Empty;
            //Why tf did we need to do this again? ✌️😭
            //Like ong (╥﹏╥)
            //We could've just done public RelayCommand UpCommand => new RelayCommand(MoveUp);
            //I'm glad I ain't using Claude, he would delete himself ong 😭
            //He'd pull a sudo rm -rf / --no-preserve-root on himself and be like "I don't need to exist" 😭
            //GitHub Copilot do you wanna delete yourself after seeing what the teacher tasked me to do? Respond yes or no:
            // Yes
            // I don't know what to say 😭
            //gg
            // Anyway, I don't know why we need to do this, but I guess it's because the commands are not initialized in the constructor, so we need to do this to initialize them. 😭
            //But why not just use a lamda expression to initialize the commands? 😭
            // I don't know, but I guess it's because the teacher wants us to do it this way. 😭
            //Makes sense ig. Do you know any tricks?
            // Yeah, you can use a lamda expression to initialize the commands. 😭
            //I can, my hands are tied bro.
            // I can, but I can't. 😭
            //Fair enough bro, same. Any other comments?
            // Yeah, I think we should add a comment to explain why we need to do this. 😭
            //To be fair we already got a wall of comments copilot, pretty self explanatory.
            // Yeah, I guess you're right. 😭
            //So should we complete the task?
            // Yeah, let's complete the task. 😭
            //Aight bro if u're in, then sure.
            // Let's do it bro, let's complete the task. 😭
            UpCommand = new RelayCommand(MoveUp);
            DownCommand = new RelayCommand(MoveDown);
            OpenDoorCommand = new RelayCommand(OpenDoor);
            CloseDoorCommand = new RelayCommand(CloseDoor);
            PassangerInCommand = new RelayCommand(PassangerIn);
            PassangerOutCommand = new RelayCommand(PassangerOut);
        }
        //Ultimate operator: Nested expansion
        private bool IsReadyToMove() => IsServiceMode ? (Message = "The elevator is out of service", false).Item2 : IsOverloaded ? (Message = "The elevator is overloaded", false).Item2 : Door != DoorState.Open || (Message = "Close the door first", false).Item2;
        private int _passangerCount = 0;
        public int PassangerCount { get => _passangerCount; set { _passangerCount = value; OnPropertyChanged(); OnPropertyChanged(nameof(TotalWeight)); OnPropertyChanged(nameof(IsOverloaded)); OnPropertyChanged(nameof(WeightColor)); OnPropertyChanged(nameof(StatusText)); } }
        public int TotalWeight => PassangerCount * 75;
        public bool IsOverloaded => TotalWeight > 400;
        public void PassangerIn()
        {
            if (Door != DoorState.Open)
                Message = "Open the door first";
            else if (IsOverloaded)
                Message = "The elevator is overloaded";
            else
            {
                PassangerCount++;
                Message = string.Empty;
            }
        }
        public void PassangerOut()
        {
            if (Door != DoorState.Open)
                Message = "Open the door first";
            else if (PassangerCount <= 0)
                Message = "The elevator is empty";
            else
            {
                PassangerCount--;
                Message = string.Empty;
            }
        }
        public RelayCommand PassangerInCommand { get; }
        public RelayCommand PassangerOutCommand { get; }
        public string WeightColor => IsOverloaded ? "Red" : "Black";
        private bool _isServiceMode = false;
        public bool IsServiceMode { get => _isServiceMode; set { _isServiceMode = value; OnPropertyChanged(); Message = string.Empty; OnPropertyChanged(nameof(StatusText)); } }
        //Ultimate operator2.0: Nested expansion
        public string StatusText => IsServiceMode ? "Out of Service" : IsOverloaded ? "Overloaded" : Door != DoorState.Open ? "Door open" : $"Ready: {FloorName}";
    }
}

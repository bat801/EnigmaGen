using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using EnigmaGen.Models;
using EnigmaGen.Services;

namespace EnigmaGen.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly PasswordGeneratorService _passwordService;
        private string _currentPassword = string.Empty;
        private double _entropy;
        private PasswordStrength _strength;
        private int _passwordLength = 16;
        private bool _isPasswordVisible = true;

        public MainViewModel()
        {
            _passwordService = new PasswordGeneratorService();
            GenerateCommand = new RelayCommand(GeneratePassword);
            CopyCommand = new RelayCommand(CopyPassword);
            ToggleVisibilityCommand = new RelayCommand(ToggleVisibility);
            GeneratePassword();
        }

        public string CurrentPassword
        {
            get => _currentPassword;
            set
            {
                _currentPassword = value;
                OnPropertyChanged();
                // При изменении пароля обновляем PasswordBox
                PasswordChanged?.Invoke(this, value);
            }
        }

        public int PasswordLength
        {
            get => _passwordLength;
            set
            {
                if (value >= 4 && value <= 64)
                {
                    _passwordLength = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsPasswordVisible
        {
            get => _isPasswordVisible;
            set
            {
                _isPasswordVisible = value;
                OnPropertyChanged();
            }
        }

        public double Entropy
        {
            get => _entropy;
            set
            {
                _entropy = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(StrengthPercentage));
            }
        }

        public PasswordStrength Strength
        {
            get => _strength;
            set
            {
                _strength = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(StrengthText));
                OnPropertyChanged(nameof(StrengthColor));
            }
        }

        public double StrengthPercentage => Math.Min(100, (Entropy / 100) * 100);

        public string StrengthText => Strength switch
        {
            PasswordStrength.Weak => "Слабый",
            PasswordStrength.Medium => "Средний",
            PasswordStrength.Strong => "Сильный",
            PasswordStrength.VeryStrong => "Очень сильный",
            _ => "Неизвестно"
        };

        public string StrengthColor => Strength switch
        {
            PasswordStrength.Weak => "#F44336",
            PasswordStrength.Medium => "#FF9800",
            PasswordStrength.Strong => "#4CAF50",
            PasswordStrength.VeryStrong => "#2196F3",
            _ => "#9E9E9E"
        };

        public ICommand GenerateCommand { get; }
        public ICommand CopyCommand { get; }
        public ICommand ToggleVisibilityCommand { get; }

        // Событие для обновления PasswordBox
        public event EventHandler<string>? PasswordChanged;

        private void GeneratePassword()
        {
            var options = new PasswordOptions
            {
                Length = PasswordLength,
                UseLowercase = true,
                UseUppercase = true,
                UseDigits = true,
                UseSpecial = true
            };

            var (password, entropy) = _passwordService.GeneratePassword(options);
            CurrentPassword = password;
            Entropy = entropy;
            Strength = _passwordService.GetStrength(entropy);
        }

        private void CopyPassword()
        {
            if (!string.IsNullOrEmpty(CurrentPassword))
            {
                Clipboard.SetText(CurrentPassword);
                // Здесь будет toast уведомление позже
            }
        }

        private void ToggleVisibility()
        {
            IsPasswordVisible = !IsPasswordVisible;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;

        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

        public void Execute(object? parameter) => _execute();
    }
}
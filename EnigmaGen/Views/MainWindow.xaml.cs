using System.Windows;
using EnigmaGen.ViewModels;

namespace EnigmaGen.Views
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();
            DataContext = _viewModel;

            // Подписываемся на изменение пароля
            _viewModel.PasswordChanged += (sender, password) =>
            {
                //HiddenPasswordBox.Password = password;
            };
        }
    }
}
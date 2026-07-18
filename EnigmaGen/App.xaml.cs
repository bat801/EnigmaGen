using System.Configuration;
using System.Data;
using System.Windows;
using EnigmaGen.Views;
using EnigmaGen.Converters;

namespace EnigmaGen
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
        }
    }
}
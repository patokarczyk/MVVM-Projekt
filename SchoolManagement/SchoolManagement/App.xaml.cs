using SchoolManagement.ViewModels;
using SchoolManagement.Views;
using System.Configuration;
using System.Data;
using System.Windows;

namespace SchoolManagement
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            MainWindow window = new MainWindow();
            window.DataContext = new MainWindowViewModel();
            MainWindow = window;
            window.Show();
        }
    }

}

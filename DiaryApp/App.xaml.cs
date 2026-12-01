using DiaryApp.Data;
using DiaryApp.Windows;
using System.Configuration;
using System.Data;
using System.Windows;

namespace DiaryApp
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        DatabaseInitializer databaseInitializer = new DatabaseInitializer();
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);


            databaseInitializer.Initialize();

            StartWindow startWindow = new StartWindow();
            Application.Current.MainWindow = startWindow;
            startWindow.Show();
        }
    }

}

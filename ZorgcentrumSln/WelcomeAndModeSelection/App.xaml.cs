using System.Configuration;
using System.Data;
using System.Windows;

namespace WelcomeAndModeSelection {
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application {
        private void Application_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e) {
            MessageBox.Show("an unhandled exception just occured: " +
                e.Exception.Message, "Unhandled Exception",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            e.Handled = true;
        }
    }

}

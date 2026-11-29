using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ZorgcentrumSln.ApplicationServicesProject.Services;
using ZorgcentrumSln.BL.Interfaces;


namespace WelcomeAndModeSelection; 
/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window {
    private AfspraakService _afspraakService;

    public MainWindow() {
        InitializeComponent();

        //IAfspraakRepository afspraakRepository = new AfspraakRepository();
    }

    private void ReadOnlyBtn_Click(object sender, RoutedEventArgs e) {
        AfspraakDashboard dashboard = new AfspraakDashboard(UserMode.ReadOnly, _afspraakService);
        dashboard.Show();
    }

    private void AdminBtn_Click(object sender, RoutedEventArgs e) {
        AfspraakDashboard dashboard = new AfspraakDashboard(UserMode.Admin, _afspraakService);
        dashboard.Show();
    }
}
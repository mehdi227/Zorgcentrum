using System.Windows;
using ZorgcentrumSln.ApplicationServices.Services;
using ZorgcentrumSln.Presentatie;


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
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


namespace WelcomeAndModeSelection; 
/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window {
    public MainWindow() {
        InitializeComponent();

        ReadOnlyBtn.Click += new RoutedEventHandler(ReadOnlyBtn_Click);
        AdminBtn.Click += new RoutedEventHandler(AdminBtn_Click);
    }

    private void ReadOnlyBtn_Click(object sender, RoutedEventArgs e) {
        ReadOnlyDashboard dashboard = new ReadOnlyDashboard();
        dashboard.Show();

        Application.Current.MainWindow = dashboard;
        this.Close();
    }

    private void AdminBtn_Click(object sender, RoutedEventArgs e) {

    }
}
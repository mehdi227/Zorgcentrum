using System.Windows;

namespace WelcomeAndModeSelection; 
/// <summary>
/// Interaction logic for AfspraakDashboard.xaml
/// </summary>
public partial class AfspraakDashboard : Window {
    private UserMode _userMode;
    public AfspraakDashboard(UserMode userMode) {
        InitializeComponent();
    }
}

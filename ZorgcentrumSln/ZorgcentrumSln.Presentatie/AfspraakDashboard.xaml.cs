using System.Collections.ObjectModel;
using System.Windows;
using ZorgcentrumSln.ApplicationServices.Dtos;
using ZorgcentrumSln.ApplicationServices.Services;
using ZorgcentrumSln.Presentatie;

namespace WelcomeAndModeSelection;

/// <summary>
/// Interaction logic for AfspraakDashboard.xaml
/// </summary>
public partial class AfspraakDashboard : Window {
    private AfspraakService _afspraakService;
    private ObservableCollection<AfspraakDto> _afspraken;

    private UserMode _userMode;

    private const string Controle = "Controle";
    private const string Operatie = "Operatie";
    private const string Consultatie = "Consultatie";

    public AfspraakDashboard(UserMode mode, AfspraakService afspraakService) {
        _afspraakService = afspraakService;

        InitializeComponent();

        //_afspraken = new ObservableCollection<AfspraakDto>(_afspraakService.GeefBeschikbareAfspraken());

        AfsprakenListView.ItemsSource = _afspraken;

        AfspraakTypeComboBox.ItemsSource = new List<String>() {
            Controle,
            Operatie,
            Consultatie
        };

        _userMode = mode;

        if (_userMode == UserMode.ReadOnly) {
            VoegToeButton.Visibility = Visibility.Collapsed;
            UpdateButton.Visibility = Visibility.Collapsed;
            VerwijderButton.Visibility = Visibility.Collapsed;
            ResetButton.Visibility = Visibility.Collapsed;
        }

        ResetDetails();
    }

    private void ResetDetails() {
        AfspraakTypeComboBox.SelectedIndex = -1;


    }

    private void AfsprakenListView_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e) {

    }

    private void ResetButton_Click(object sender, RoutedEventArgs e) {

    }

    private void UpdateButton_Click(object sender, RoutedEventArgs e) {

    }

    private void VerwijderButton_Click(object sender, RoutedEventArgs e) {

    }

    private void VoegToeButton_Click(object sender, RoutedEventArgs e) {

    }

    private void AfspraakTypeComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e) {

    }

    private void AfspraakDatePicker_SelectedDateChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e) {

    }

    private void AfdelingFilterTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e) {

    }
}

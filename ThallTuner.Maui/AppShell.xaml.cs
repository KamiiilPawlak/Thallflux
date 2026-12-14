using ThallTuner.Maui.Views;

namespace ThallTuner.Maui;

public partial class AppShell : Shell
{
    public AppShell(TunerPage tunerPage, PresetsPage presetsPage, SettingsPage settingsPage)
    {
        InitializeComponent();

        TunerTab.Content = tunerPage;
        PresetsTab.Content = presetsPage;
        SettingsTab.Content = settingsPage;
    }
}

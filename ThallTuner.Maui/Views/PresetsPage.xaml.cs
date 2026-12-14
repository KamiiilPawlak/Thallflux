using ThallTuner.Maui.ViewModels;

namespace ThallTuner.Maui.Views;

public partial class PresetsPage : ContentPage
{
    public PresetsPage(PresetsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}

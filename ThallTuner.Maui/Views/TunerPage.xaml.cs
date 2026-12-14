using ThallTuner.Maui.ViewModels;

namespace ThallTuner.Maui.Views;

public partial class TunerPage : ContentPage
{
    public TunerPage(TunerViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}

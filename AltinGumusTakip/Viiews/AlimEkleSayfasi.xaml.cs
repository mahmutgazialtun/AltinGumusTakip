using AltinGumusTakip.ViewModels;

namespace AltinGumusTakip.Views;

public partial class AlimEkleSayfasi : ContentPage
{
    public AlimEkleSayfasi(AlimEkleViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
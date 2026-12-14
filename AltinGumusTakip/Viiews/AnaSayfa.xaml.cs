using AltinGumusTakip.ViewModels;

namespace AltinGumusTakip.Views;

public partial class AnaSayfa : ContentPage
{
    private readonly AnaSayfaViewModel _viewModel;

    public AnaSayfa(AnaSayfaViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.YukleAsync();
    }
}
using AltinGumusTakip.ViewModels;

namespace AltinGumusTakip.Views;

public partial class AlimGecmisiSayfasi : ContentPage
{
    private readonly AlimGecmisiViewModel _viewModel;

    public AlimGecmisiSayfasi(AlimGecmisiViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Düzenleme / ekleme sayfasından dönüldüğünde liste yenilenir.
        await _viewModel.YukleAsync();
    }
}
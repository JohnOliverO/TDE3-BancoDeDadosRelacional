using Aplicativo_TDE_BancoDeDadosRelacional_John_Oliver.ViewModels;

namespace Aplicativo_TDE_BancoDeDadosRelacional_John_Oliver.Views;

public partial class ComprasPage : ContentPage
{
    private readonly CompraViewModel _viewModel;

    public ComprasPage(CompraViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CarregarDadosAsync();
    }
}
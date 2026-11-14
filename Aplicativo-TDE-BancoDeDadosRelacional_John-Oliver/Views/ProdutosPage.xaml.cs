using Aplicativo_TDE_BancoDeDadosRelacional_John_Oliver.ViewModels;

namespace Aplicativo_TDE_BancoDeDadosRelacional_John_Oliver.Views;

public partial class ProdutosPage : ContentPage
{
    private readonly ProdutoViewModel _viewModel;

    public ProdutosPage(ProdutoViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CarregarAsync();
    }
}
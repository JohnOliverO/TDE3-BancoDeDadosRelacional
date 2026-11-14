using Aplicativo_TDE_BancoDeDadosRelacional_John_Oliver.ViewModels;

namespace Aplicativo_TDE_BancoDeDadosRelacional_John_Oliver.Views;

public partial class ClientesPage : ContentPage
{
    private readonly ClienteViewModel _viewModel;

    public ClientesPage(ClienteViewModel viewModel)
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
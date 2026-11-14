using Aplicativo_TDE_BancoDeDadosRelacional_John_Oliver.Models;
using Aplicativo_TDE_BancoDeDadosRelacional_John_Oliver.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Aplicativo_TDE_BancoDeDadosRelacional_John_Oliver.ViewModels
{
    public partial class ClienteViewModel : ObservableObject
    {
        private readonly DatabaseService _db;

        public ObservableCollection<Cliente> Clientes { get; } = new();

        [ObservableProperty] private int codigoCliente;
        [ObservableProperty] private string nome = string.Empty;
        [ObservableProperty] private string rg = string.Empty;
        [ObservableProperty] private string telefone = string.Empty;

        public ClienteViewModel(DatabaseService db)
        {
            _db = db;
        }

        [RelayCommand]
        public async Task CarregarAsync()
        {
            Clientes.Clear();
            var lista = await _db.GetClientesAsync();
            foreach (var c in lista) Clientes.Add(c);
        }

        [RelayCommand]
        public async Task SalvarAsync()
        {
            // Validações no back-end antes de acessar o banco
            if (string.IsNullOrWhiteSpace(Nome) || Nome.Length > 50)
            {
                await Shell.Current.DisplayAlert("Validação", "Informe um nome válido (máx. 50 caracteres).", "OK");
                return;
            }

            // Valida se possui exatamente 11 dígitos e se todos são números
            string rgLimpo = Rg?.Trim() ?? string.Empty; // (use RgTexto se manteve o nome acima)
            if (rgLimpo.Length != 11 || !rgLimpo.All(char.IsDigit))
            {
                await Shell.Current.DisplayAlert("Atenção", "O RG deve conter exatamente 11 números.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(Telefone) || Telefone.Length > 14)
            {
                await Shell.Current.DisplayAlert("Validação", "Informe um telefone válido (máx. 14 caracteres).", "OK");
                return;
            }

            var cliente = new Cliente
            {
                CodigoCliente = CodigoCliente,
                Nome = Nome.Trim(),
                RG = rgLimpo,
                Telefone = Telefone.Trim()
            };

            await _db.SaveClienteAsync(cliente);
            LimparFormulario();
            await CarregarAsync();
        }

        [RelayCommand]
        public void Editar(Cliente cliente)
        {
            CodigoCliente = cliente.CodigoCliente;
            Nome = cliente.Nome;
            Rg = cliente.RG;
            Telefone = cliente.Telefone;
        }

        [RelayCommand]
        public async Task ExcluirAsync(Cliente cliente)
        {
            await _db.DeleteClienteAsync(cliente);
            await CarregarAsync();
        }

        [RelayCommand]
        public void LimparFormulario()
        {
            CodigoCliente = 0;
            Nome = string.Empty;
            Rg = string.Empty;
            Telefone = string.Empty;
        }
    }
}

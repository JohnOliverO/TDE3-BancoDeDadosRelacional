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
    public partial class ProdutoViewModel : ObservableObject
    {
        private readonly DatabaseService _db;

        public ObservableCollection<Produto> Produtos { get; } = new();

        [ObservableProperty] private int codigoProduto;
        [ObservableProperty] private string nomeProduto = string.Empty;
        [ObservableProperty] private string tipo = string.Empty;
        [ObservableProperty] private string precoTexto = string.Empty;
        [ObservableProperty] private string estoqueTexto = string.Empty;

        public ProdutoViewModel(DatabaseService db)
        {
            _db = db;
        }

        [RelayCommand]
        public async Task CarregarAsync()
        {
            Produtos.Clear();
            var lista = await _db.GetProdutosAsync();
            foreach (var p in lista) Produtos.Add(p);
        }

        [RelayCommand]
        public async Task SalvarAsync()
        {
            // Validações no back-end
            if (string.IsNullOrWhiteSpace(NomeProduto) || NomeProduto.Length > 50)
            {
                await Shell.Current.DisplayAlert("Validação", "Nome do produto inválido (máx. 50 caracteres).", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(Tipo) || Tipo.Length > 50)
            {
                await Shell.Current.DisplayAlert("Validação", "Tipo do produto inválido (máx. 50 caracteres).", "OK");
                return;
            }

            if (!decimal.TryParse(PrecoTexto, out decimal preco) || preco <= 0)
            {
                await Shell.Current.DisplayAlert("Validação", "O preço deve ser maior que zero.", "OK");
                return;
            }

            if (!int.TryParse(EstoqueTexto, out int estoque) || estoque < 0)
            {
                await Shell.Current.DisplayAlert("Validação", "A quantidade em estoque não pode ser negativa.", "OK");
                return;
            }

            var produto = new Produto
            {
                CodigoProduto = CodigoProduto,
                NomeProduto = NomeProduto.Trim(),
                Tipo = Tipo.Trim(),
                Preco = preco,
                QtdEstoque = estoque
            };

            await _db.SaveProdutoAsync(produto);
            LimparFormulario();
            await CarregarAsync();
        }

        [RelayCommand]
        public void Editar(Produto produto)
        {
            CodigoProduto = produto.CodigoProduto;
            NomeProduto = produto.NomeProduto;
            Tipo = produto.Tipo;
            PrecoTexto = produto.Preco.ToString("F2");
            EstoqueTexto = produto.QtdEstoque.ToString();
        }

        [RelayCommand]
        public async Task ExcluirAsync(Produto produto)
        {
            await _db.DeleteProdutoAsync(produto);
            await CarregarAsync();
        }

        [RelayCommand]
        public void LimparFormulario()
        {
            CodigoProduto = 0;
            NomeProduto = string.Empty;
            Tipo = string.Empty;
            PrecoTexto = string.Empty;
            EstoqueTexto = string.Empty;
        }
    }
}

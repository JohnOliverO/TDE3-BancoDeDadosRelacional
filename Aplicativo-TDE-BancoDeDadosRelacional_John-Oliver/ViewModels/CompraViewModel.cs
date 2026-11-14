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
    public partial class CompraViewModel : ObservableObject
    {
        private readonly DatabaseService _db;

        public ObservableCollection<Cliente> Clientes { get; } = new();
        public ObservableCollection<Produto> Produtos { get; } = new();
        public ObservableCollection<ItemCompra> ItensCarrinho { get; } = new();
        public ObservableCollection<Compra> HistoricoCompras { get; } = new();

        [ObservableProperty] private int codigoCompra;
        [ObservableProperty] private Cliente? clienteSelecionado;
        [ObservableProperty] private Produto? produtoSelecionado;
        [ObservableProperty] private string quantidadeTexto = "1";
        [ObservableProperty] private DateTime dataCompra = DateTime.Now;
        [ObservableProperty] private decimal valorTotal;

        public CompraViewModel(DatabaseService db)
        {
            _db = db;
        }

        [RelayCommand]
        public async Task CarregarDadosAsync()
        {
            Clientes.Clear();
            foreach (var c in await _db.GetClientesAsync()) Clientes.Add(c);

            Produtos.Clear();
            foreach (var p in await _db.GetProdutosAsync()) Produtos.Add(p);

            HistoricoCompras.Clear();
            foreach (var comp in await _db.GetComprasAsync()) HistoricoCompras.Add(comp);
        }

        [RelayCommand]
        public async Task AdicionarItemAsync()
        {
            if (ProdutoSelecionado is null)
            {
                await Shell.Current.DisplayAlert("Validação", "Selecione um produto.", "OK");
                return;
            }

            if (!int.TryParse(QuantidadeTexto, out int qtd) || qtd <= 0)
            {
                await Shell.Current.DisplayAlert("Validação", "Informe uma quantidade válida maior que zero.", "OK");
                return;
            }

            if (qtd > ProdutoSelecionado.QtdEstoque)
            {
                await Shell.Current.DisplayAlert("Validação", $"Estoque insuficiente. Disponível: {ProdutoSelecionado.QtdEstoque}.", "OK");
                return;
            }

            var item = new ItemCompra
            {
                CodigoProduto = ProdutoSelecionado.CodigoProduto,
                Produto = ProdutoSelecionado,
                Quantidade = qtd,
                ValorParcial = ProdutoSelecionado.Preco * qtd
            };

            ItensCarrinho.Add(item);
            RecalcularTotal();
            QuantidadeTexto = "1";
        }

        [RelayCommand]
        public async Task RemoverItemAsync(ItemCompra item)
        {
            ItensCarrinho.Remove(item);
            if (item.CodigoItem > 0)
            {
                await _db.DeleteItemCompraAsync(item);
            }
            RecalcularTotal();
        }

        private void RecalcularTotal()
        {
            ValorTotal = ItensCarrinho.Sum(i => i.ValorParcial);
        }

        [RelayCommand]
        public async Task FinalizarCompraAsync()
        {
            if (ClienteSelecionado is null)
            {
                await Shell.Current.DisplayAlert("Validação", "Selecione um cliente para a compra.", "OK");
                return;
            }

            if (ItensCarrinho.Count == 0)
            {
                await Shell.Current.DisplayAlert("Validação", "Adicione pelo menos um item à compra.", "OK");
                return;
            }

            var compra = new Compra
            {
                CodigoCompra = CodigoCompra,
                CodigoCliente = ClienteSelecionado.CodigoCliente,
                Cliente = ClienteSelecionado,
                DataCompra = DataCompra,
                ValorTotal = ValorTotal,
                Itens = ItensCarrinho.ToList()
            };

            await _db.SaveCompraAsync(compra);

            // Atualiza estoque dos produtos se for nova compra
            if (CodigoCompra == 0)
            {
                foreach (var item in ItensCarrinho)
                {
                    if (item.Produto is not null)
                    {
                        item.Produto.QtdEstoque -= item.Quantidade;
                        await _db.SaveProdutoAsync(item.Produto);
                    }
                }
            }

            LimparCompra();
            await CarregarDadosAsync();
        }

        [RelayCommand]
        public void EditarCompra(Compra compra)
        {
            CodigoCompra = compra.CodigoCompra;
            DataCompra = compra.DataCompra;
            ClienteSelecionado = Clientes.FirstOrDefault(c => c.CodigoCliente == compra.CodigoCliente);

            ItensCarrinho.Clear();
            foreach (var item in compra.Itens)
            {
                item.Produto ??= Produtos.FirstOrDefault(p => p.CodigoProduto == item.CodigoProduto);
                ItensCarrinho.Add(item);
            }
            RecalcularTotal();
        }

        [RelayCommand]
        public async Task ExcluirCompraAsync(Compra compra)
        {
            await _db.DeleteCompraAsync(compra);
            await CarregarDadosAsync();
        }

        [RelayCommand]
        public void LimparCompra()
        {
            CodigoCompra = 0;
            ClienteSelecionado = null;
            ProdutoSelecionado = null;
            ItensCarrinho.Clear();
            ValorTotal = 0;
            DataCompra = DateTime.Now;
        }
    }
}

using Aplicativo_TDE_BancoDeDadosRelacional_John_Oliver.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;
using SQLiteNetExtensionsAsync.Extensions;

namespace Aplicativo_TDE_BancoDeDadosRelacional_John_Oliver.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _db;

        private async Task InitAsync()
        {
            if (_db is not null) return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "LojaRelational.db3");
            _db = new SQLiteAsyncConnection(dbPath);

            await _db.CreateTableAsync<Cliente>();
            await _db.CreateTableAsync<Produto>();
            await _db.CreateTableAsync<Compra>();
            await _db.CreateTableAsync<ItemCompra>();
        }

        // --- CRUD CLIENTE ---
        public async Task<List<Cliente>> GetClientesAsync()
        {
            await InitAsync();
            return await _db!.GetAllWithChildrenAsync<Cliente>();
        }

        public async Task SaveClienteAsync(Cliente cliente)
        {
            await InitAsync();
            if (cliente.CodigoCliente == 0)
                await _db!.InsertAsync(cliente);
            else
                await _db!.UpdateAsync(cliente);
        }

        public async Task DeleteClienteAsync(Cliente cliente)
        {
            await InitAsync();
            await _db!.DeleteAsync(cliente, recursive: true);
        }

        // --- CRUD PRODUTO ---
        public async Task<List<Produto>> GetProdutosAsync()
        {
            await InitAsync();
            return await _db!.GetAllWithChildrenAsync<Produto>();
        }

        public async Task SaveProdutoAsync(Produto produto)
        {
            await InitAsync();
            if (produto.CodigoProduto == 0)
                await _db!.InsertAsync(produto);
            else
                await _db!.UpdateAsync(produto);
        }

        public async Task DeleteProdutoAsync(Produto produto)
        {
            await InitAsync();
            await _db!.DeleteAsync(produto, recursive: true);
        }

        // --- CRUD COMPRA E ITEMCOMPRA ---
        public async Task<List<Compra>> GetComprasAsync()
        {
            await InitAsync();
            return await _db!.GetAllWithChildrenAsync<Compra>(recursive: true);
        }

        public async Task SaveCompraAsync(Compra compra)
        {
            await InitAsync();
            if (compra.CodigoCompra == 0)
            {
                await _db!.InsertWithChildrenAsync(compra, recursive: true);
            }
            else
            {
                await _db!.UpdateWithChildrenAsync(compra);
            }
        }

        public async Task DeleteCompraAsync(Compra compra)
        {
            await InitAsync();
            await _db!.DeleteAsync(compra, recursive: true);
        }

        // --- CRUD DIRETO DE ITEMCOMPRA ---
        public async Task<List<ItemCompra>> GetItensByCompraAsync(int codigoCompra)
        {
            await InitAsync();
            var todos = await _db!.GetAllWithChildrenAsync<ItemCompra>();
            return todos.Where(i => i.CodigoCompra == codigoCompra).ToList();
        }

        public async Task SaveItemCompraAsync(ItemCompra item)
        {
            await InitAsync();
            if (item.CodigoItem == 0)
                await _db!.InsertAsync(item);
            else
                await _db!.UpdateAsync(item);
        }

        public async Task DeleteItemCompraAsync(ItemCompra item)
        {
            await InitAsync();
            await _db!.DeleteAsync(item);
        }
    }
}

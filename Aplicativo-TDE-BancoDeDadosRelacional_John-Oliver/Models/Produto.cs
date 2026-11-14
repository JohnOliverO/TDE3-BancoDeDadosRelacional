using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aplicativo_TDE_BancoDeDadosRelacional_John_Oliver.Models
{
    [SQLite.Table("Produto")]
    public class Produto  
    {
        [PrimaryKey, AutoIncrement]
        public int CodigoProduto { get; set; }

        [MaxLength(50), NotNull]
        public string NomeProduto { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Tipo { get; set; } = string.Empty;

        public decimal Preco { get; set; }

        public int QtdEstoque { get; set; }

        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<ItemCompra> ItensCompra { get; set; } = new();
    }
}

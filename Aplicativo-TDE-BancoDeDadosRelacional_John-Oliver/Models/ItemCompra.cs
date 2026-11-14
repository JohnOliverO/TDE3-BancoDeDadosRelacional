using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aplicativo_TDE_BancoDeDadosRelacional_John_Oliver.Models
{
    [SQLite.Table("ItemCompra")]
    public class ItemCompra
    {
        [PrimaryKey, AutoIncrement]
        public int CodigoItem { get; set; }

        [ForeignKey(typeof(Produto))]
        public int CodigoProduto { get; set; }

        [ForeignKey(typeof(Compra))]
        public int CodigoCompra { get; set; }

        public int Quantidade { get; set; }

        public decimal ValorParcial { get; set; }

        [ManyToOne]
        public Produto? Produto { get; set; }

        [ManyToOne]
        public Compra? Compra { get; set; }
    }
}

using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aplicativo_TDE_BancoDeDadosRelacional_John_Oliver.Models
{
    [SQLite.Table("Compra")]
    public class Compra
    {
        [PrimaryKey, AutoIncrement]
        public int CodigoCompra { get; set; }

        public DateTime DataCompra { get; set; } = DateTime.Now;

        public decimal ValorTotal { get; set; }

        [ForeignKey(typeof(Cliente))]
        public int CodigoCliente { get; set; }

        [ManyToOne]
        public Cliente? Cliente { get; set; }

        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<ItemCompra> Itens { get; set; } = new();
    }
}

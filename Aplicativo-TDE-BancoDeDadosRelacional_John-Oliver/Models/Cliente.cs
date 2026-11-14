using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using SQLite;
using SQLiteNetExtensions.Attributes;

namespace Aplicativo_TDE_BancoDeDadosRelacional_John_Oliver.Models
{
    [SQLite.Table("Cliente")]
    public class Cliente
    {
        [PrimaryKey, AutoIncrement]
        public int CodigoCliente { get; set; }

        [SQLite.MaxLength(50), SQLite.NotNull]
        public string Nome { get; set; } = string.Empty;

        [SQLite.MaxLength(11)]
        public string RG { get; set; } = string.Empty;

        [SQLite.MaxLength(14)]
        public string Telefone { get; set; } = string.Empty;

        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<Compra> Compras { get; set; } = new();
    }
}

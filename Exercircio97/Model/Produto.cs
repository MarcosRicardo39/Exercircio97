using System;
using System.Collections.Generic;
using System.Text;

namespace Exercircio97.Model
{
    public class Produto
    {

        public Produto(int id, string nome, decimal preco)
        {
            Id = id;
            Nome = nome;
            Preco = preco;
        }

        public int Id { get; set; }
        public string? Nome { get; set; }
        public decimal Preco { get; set; }
    }
}

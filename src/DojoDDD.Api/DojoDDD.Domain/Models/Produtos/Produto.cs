using DojoDDD.Api.DojoDDD.Domain.Common;
using System;

namespace DojoDDD.Api.DojoDDD.Domain
{
    public class Produto
    {
        public int Id { get; private set; }
        public string Descricao { get; private set; }
        public decimal Estoque { get; private set; }
        public decimal PrecoUnitario { get; private set; }
        public decimal ValorMinimoDeCompra { get; private set; }

        private Produto()
        {
        }

        public static Produto Criar(int id, string descricao, decimal estoque, decimal precoUnitario, decimal valorMinimoDeCompra)
        {
            return new Produto
            {
                Id = Guard.Positivo(id, nameof(id)),
                Descricao = Guard.TextoObrigatorio(descricao, nameof(descricao)),
                Estoque = Math.Round(Guard.NaoNegativo(estoque, nameof(estoque)), 2),
                PrecoUnitario = Math.Round(Guard.NaoNegativo(precoUnitario, nameof(precoUnitario)), 2),
                ValorMinimoDeCompra = Math.Round(Guard.NaoNegativo(valorMinimoDeCompra, nameof(valorMinimoDeCompra)), 2)
            };
        }

        public decimal CalcularValorOperacao(int quantidade)
        {
            return Math.Round(PrecoUnitario * quantidade, 2);
        }

        public bool AtendeValorMinimo(int quantidade)
        {
            return CalcularValorOperacao(quantidade) >= ValorMinimoDeCompra;
        }

        public bool PossuiEstoque(int quantidade)
        {
            return Estoque >= quantidade;
        }

        public void DebitarEstoque(int quantidade)
        {
            Guard.Positivo(quantidade, nameof(quantidade));
            if (!PossuiEstoque(quantidade))
                throw new InvalidOperationException(Mensagens.EstoqueInsuficiente);

            Estoque = Math.Round(Estoque - quantidade, 2);
        }

        public void RestaurarEstoque(int quantidade)
        {
            Guard.Positivo(quantidade, nameof(quantidade));
            Estoque = Math.Round(Estoque + quantidade, 2);
        }
    }
}

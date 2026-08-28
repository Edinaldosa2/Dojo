using DojoDDD.Api.DojoDDD.Domain.Common;
using System;

namespace DojoDDD.Api.DojoDDD.Domain
{
    public class OrdemCompra
    {
        public string Id { get; private set; }
        public DateTime DataOperacao { get; private set; }
        public int ProdutoId { get; private set; }
        public string ClienteId { get; private set; }
        public int QuantidadeSolicitada { get; private set; }
        public decimal ValorOperacao { get; private set; }
        public decimal PrecoUnitario { get; private set; }
        public OrdemCompraStatus Status { get; private set; }

        private OrdemCompra()
        {
            Id = Guid.NewGuid().ToString();
            Status = OrdemCompraStatus.Solicitado;
            DataOperacao = DateTime.UtcNow;
        }

        public static OrdemCompra Criar(string clienteId, int produtoId, int quantidadeSolicitada, decimal precoUnitario, decimal valorOperacao)
        {
            return new OrdemCompra
            {
                ClienteId = Guard.TextoObrigatorio(clienteId, nameof(clienteId)),
                ProdutoId = Guard.Positivo(produtoId, nameof(produtoId)),
                QuantidadeSolicitada = Guard.Positivo(quantidadeSolicitada, nameof(quantidadeSolicitada)),
                PrecoUnitario = Math.Round(Guard.NaoNegativo(precoUnitario, nameof(precoUnitario)), 2),
                ValorOperacao = Math.Round(Guard.NaoNegativo(valorOperacao, nameof(valorOperacao)), 2),
                Status = OrdemCompraStatus.Solicitado,
                DataOperacao = DateTime.UtcNow
            };
        }

        public bool PodeAnalisar() => Status.PodeAnalisar();
        public bool PodeFechar() => Status.PodeFechar();
        public bool PodeCancelar() => Status.PodeCancelar();

        public void MarcarEmAnalise()
        {
            if (!PodeAnalisar())
                throw new InvalidOperationException(Mensagens.StatusInvalidoParaAnalise);

            Status = OrdemCompraStatus.EmAnalise;
        }

        public void Fechar()
        {
            if (!PodeFechar())
                throw new InvalidOperationException(Mensagens.StatusInvalidoParaFechar);

            Status = OrdemCompraStatus.Fechado;
        }

        public void Cancelar()
        {
            if (!PodeCancelar())
                throw new InvalidOperationException(Mensagens.StatusInvalidoParaCancelar);

            Status = OrdemCompraStatus.Cancelado;
        }
    }
}

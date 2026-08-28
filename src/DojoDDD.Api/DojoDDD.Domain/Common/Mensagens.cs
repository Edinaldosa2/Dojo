namespace DojoDDD.Api.DojoDDD.Domain.Common
{
    public static class Mensagens
    {
        public const string ClienteIdObrigatorio = "Identificador do cliente é obrigatório.";
        public const string ClienteNaoEncontrado = "Cliente não encontrado.";
        public const string ProdutoIdInvalido = "Identificador do produto é inválido.";
        public const string ProdutoNaoEncontrado = "Produto não encontrado.";
        public const string OrdemIdObrigatorio = "Identificador da ordem de compra é obrigatório.";
        public const string OrdemNaoEncontrada = "Ordem de compra não encontrada.";
        public const string QuantidadeInvalida = "Quantidade solicitada deve ser maior que zero.";
        public const string EstoqueInsuficiente = "Quantidade em estoque não suficiente para compra.";
        public const string ValorMinimoNaoAtendido = "Valor mínimo de compra não atendido.";
        public const string SaldoInsuficiente = "Cliente não possui saldo suficiente para compra.";
        public const string StatusInvalidoParaAnalise = "Somente ordens com status Solicitado podem ir para análise.";
        public const string StatusInvalidoParaFechar = "Somente ordens com status EmAnalise podem ser fechadas.";
        public const string StatusInvalidoParaCancelar = "Somente ordens Solicitado ou EmAnalise podem ser canceladas.";
        public const string DadosClienteObrigatorios = "Informe ao menos nome ou endereço para atualizar o cliente.";
        public const string FalhaAlterarStatus = "Não foi possível alterar o status da ordem de compra.";
        public const string IdempotencyKeyInvalida = "Idempotency-Key inválida.";
    }
}

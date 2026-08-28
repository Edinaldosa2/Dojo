namespace DojoDDD.Api.DojoDDD.Domain
{
    public static class OrdemCompraStatusExtensions
    {
        public static bool PodeAnalisar(this OrdemCompraStatus status)
        {
            return status == OrdemCompraStatus.Solicitado;
        }

        public static bool PodeFechar(this OrdemCompraStatus status)
        {
            return status == OrdemCompraStatus.EmAnalise;
        }

        public static bool PodeCancelar(this OrdemCompraStatus status)
        {
            return status == OrdemCompraStatus.Solicitado || status == OrdemCompraStatus.EmAnalise;
        }

        public static bool EstaEncerrada(this OrdemCompraStatus status)
        {
            return status == OrdemCompraStatus.Fechado || status == OrdemCompraStatus.Cancelado;
        }
    }
}

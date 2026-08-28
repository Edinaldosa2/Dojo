using DojoDDD.Api.DojoDDD.Domain;
using DojoDDD.Api.Helpers;

namespace DojoDDD.Api.Models
{
    public class PagedQuery
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = Paginacao.PageSizePadrao;
        public string Sort { get; set; }
    }

    public class ClienteFiltro : PagedQuery
    {
        public string Nome { get; set; }
        public decimal? SaldoMin { get; set; }
        public decimal? SaldoMax { get; set; }
    }

    public class ProdutoFiltro : PagedQuery
    {
        public string Descricao { get; set; }
    }

    public class OrdemCompraFiltro : PagedQuery
    {
        public string ClienteId { get; set; }
        public int? ProdutoId { get; set; }
        public OrdemCompraStatus? Status { get; set; }
    }
}

namespace DojoDDD.Api.Models
{
    public class RegistrarOrdemCompraRequest
    {
        public string ClienteId { get; set; }
        public int ProdutoId { get; set; }
        public int QuantidadeSolicitada { get; set; }
    }
}

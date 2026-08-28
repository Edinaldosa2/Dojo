using System.ComponentModel.DataAnnotations;

namespace DojoDDD.Api.Models
{
    public class RegistrarOrdemCompraRequest
    {
        [Required(ErrorMessage = "Identificador do cliente é obrigatório.")]
        [MaxLength(64, ErrorMessage = "Identificador do cliente é inválido.")]
        public string ClienteId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Identificador do produto é inválido.")]
        public int ProdutoId { get; set; }

        [Range(1, 100000, ErrorMessage = "Quantidade solicitada deve ser maior que zero.")]
        public int QuantidadeSolicitada { get; set; }
    }
}

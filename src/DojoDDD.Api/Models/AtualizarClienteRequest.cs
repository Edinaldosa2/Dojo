using System.ComponentModel.DataAnnotations;

namespace DojoDDD.Api.Models
{
    public class AtualizarClienteRequest
    {
        [MaxLength(200, ErrorMessage = "Nome deve ter no máximo 200 caracteres.")]
        public string Nome { get; set; }

        [MaxLength(500, ErrorMessage = "Endereço deve ter no máximo 500 caracteres.")]
        public string Endereco { get; set; }
    }
}

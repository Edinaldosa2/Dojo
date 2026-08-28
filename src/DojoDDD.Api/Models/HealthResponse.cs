using System;

namespace DojoDDD.Api.Models
{
    public class HealthResponse
    {
        public string Status { get; set; }
        public DateTime StartedAt { get; set; }
        public string Uptime { get; set; }
        public int Clientes { get; set; }
        public int Produtos { get; set; }
        public int OrdensCompra { get; set; }
    }
}

using System.Collections.Generic;

namespace DojoDDD.Api.Models
{
    public class ApiProblemDetails
    {
        public string Type { get; set; }
        public string Title { get; set; }
        public int Status { get; set; }
        public string Detail { get; set; }
        public string Instance { get; set; }
        public string CorrelationId { get; set; }
        public IEnumerable<string> Errors { get; set; }
    }
}

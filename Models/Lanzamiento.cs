using System.Text.Json.Serialization;

namespace ApiMvc.Models
{
    public class Lanzamiento
    {
        [JsonPropertyName("name")]
        public string nombre { get; set; }

        [JsonPropertyName("date_utc")]
        public string fecha_utc { get; set; }

        [JsonPropertyName("success")]
        public bool? exito { get; set; }

        [JsonPropertyName("links")]
        public Enlaces enlaces { get; set; }
    }

    public class Enlaces
    {
        [JsonPropertyName("patch")]
        public Parche parche { get; set; }
    }

    public class Parche
    {
        [JsonPropertyName("small")]
        public string pequeno { get; set; }

        [JsonPropertyName("large")]
        public string grande { get; set; }
    }
}

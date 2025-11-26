using System.Net.Http;
using System.Text.Json;
using ApiMvc.Models;

namespace ApiMvc.Services
{
    public class SpaceXServicio
    {
        private readonly HttpClient _cliente;

        public SpaceXServicio(HttpClient cliente)
        {
            _cliente = cliente;
        }

        public async Task<List<Lanzamiento>> ObtenerLanzamientos()
        {
            var url = "https://api.spacexdata.com/v4/launches";

            var respuesta = await _cliente.GetStringAsync(url);

            var opciones = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<List<Lanzamiento>>(respuesta, opciones);
        }
    }
}

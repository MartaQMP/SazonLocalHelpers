using System.Globalization;
using System.Net.Http.Json;

namespace SazonLocalHelpers.Helpers
{
    public static class HelperMap
    {
        public class NominatimResponse
        {
            public string lat { get; set; }
            public string lon { get; set; }
        }

        public static async Task<(decimal latitud, decimal longitud)> GetCoordenadasAsync(string calle, string municipio, string provincia)
        {
            string direccionCompleta = $"{calle}, {municipio}, {provincia}, España";

            using (HttpClient client = new HttpClient())
            {
                client.DefaultRequestHeaders.Add("User-Agent", "SazonLocalApp");
                string url = $"https://nominatim.openstreetmap.org/search?format=json&q={Uri.EscapeDataString(direccionCompleta)}";

                try
                {
                    var resultados = await client.GetFromJsonAsync<List<NominatimResponse>>(url);

                    if (resultados != null && resultados.Count > 0)
                    {
                        decimal latitud = decimal.Parse(resultados[0].lat, CultureInfo.InvariantCulture);
                        decimal longitud = decimal.Parse(resultados[0].lon, CultureInfo.InvariantCulture);
                        return (latitud, longitud);
                    }
                }
                catch (Exception){}
            }
            return (0, 0); 
        }
    }
}

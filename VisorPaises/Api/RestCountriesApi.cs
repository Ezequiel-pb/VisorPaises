using System.Net.Http;  
using System.Text.Json;  
using System.Threading;  
using System.Threading.Tasks; 
using System.Drawing;   

namespace VisorPaises.Api
{
    
    // Clase que representa la información de un país
   
    public class CountryInfo
    {
        
        public string Nombre { get; set; }
    
        public string Capital { get; set; }
       
        public long Poblacion { get; set; }
       
        public string Continente { get; set; }

        public string FlagUrl { get; set; }
      
        public string Texto =>
            $"Nombre: {Nombre}\nCapital: {Capital}\nPoblación: {Poblacion}\nContinente: {Continente}";
    }

    
    // Clase que se encarga de conectarse a la API de RestCountries
    
    public class RestCountriesApi
    {
        
        private readonly HttpClient _httpClient;

        // Constructor: inicializa el cliente HTTP
        public RestCountriesApi()
        {
            _httpClient = new HttpClient();
        }

        // Método asincrónico para obtener la información de un país
        // Recibe el nombre del país y un token de cancelación
        public async Task<CountryInfo> GetCountryInfoAsync(string countryName, CancellationToken token)
        {
            
            string url = $"https://restcountries.com/v3.1/name/{countryName}";

            var response = await _httpClient.GetAsync(url, token);

            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync(token);

            // Convierte la respuesta en un documento JSON
            var json = await JsonDocument.ParseAsync(stream, cancellationToken: token);

            // Accede al primer objeto del resultado JSON
            var root = json.RootElement[0];

            string name = root.GetProperty("name").GetProperty("common").GetString();

            string capital = root.TryGetProperty("capital", out var capitalProp) ? capitalProp[0].GetString() : "N/A";

            long poblacion = root.GetProperty("population").GetInt64();

            string flagUrl = root.GetProperty("flags").GetProperty("png").GetString();

            string continente = root.GetProperty("region").GetString();

            // Devuelve un objeto con toda la información del país
            return new CountryInfo
            {
                Nombre = name,
                Capital = capital,
                Poblacion = poblacion,
                FlagUrl = flagUrl,
                Continente = continente
            };
        }
    }
}


using static System.Runtime.InteropServices.JavaScript.JSType;

namespace VisorPaises.Models
{
    
    public class Country
    {
        public string Nombre { get; set; }
        public string Capital { get; set; }
        public long Poblacion { get; set; }
        public string Continente { get; set; }
        public string FlagUrl { get; set; }

        // Para mostrar en el label
        public string Texto =>
            $"Nombre: {Nombre}\nCapital: {Capital}\nPoblación: {Poblacion:N0}\nContinente: {Continente}";


    }


}

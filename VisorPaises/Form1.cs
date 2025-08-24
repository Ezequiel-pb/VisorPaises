using System;                     
using System.Drawing;             
using System.Threading;           
using System.Threading.Tasks;     
using System.Windows.Forms;       
using VisorPaises.Api;            
using Newtonsoft.Json.Linq;      



namespace VisorPaises
{
    public partial class Form1 : Form
    {
        // Lista que guarda los países que el usuario ha buscado (para llenar el historial).
        private readonly List<CountryInfo> paisesBuscados = new List<CountryInfo>();

        // Instancia del servicio que consulta la API de RestCountries.
        private readonly RestCountriesApi _api;

        // Token de cancelación para poder detener una búsqueda en curso con el botón Cancelar.
        private CancellationTokenSource _cts;

        // Tiempo de espera simulado antes de mostrar resultados (en segundos).
        private int tiempoBusquedaSegundos = 5;

        public Form1()
        {
            InitializeComponent();
            _api = new RestCountriesApi(); // Crea la instancia del servicio de API
        }


        private async Task MostrarCuentaRegresivaAsync(int segundos, CancellationToken token)
        {
            for (int i = segundos; i > 0; i--) // Va de 5 hasta 1
            {

                lblResultado.Invoke(() => lblResultado.Text = $"Buscando... ({i}s restantes)");

                await Task.Delay(1000, token);
                token.ThrowIfCancellationRequested(); // Si el usuario canceló, lanza excepción
            }
        }

        // Evento que se ejecuta cuando el usuario hace clic en "Buscar".
        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            string nombrePais = txtPais.Text.Trim(); // Lee lo escrito en la caja de texto
            if (string.IsNullOrWhiteSpace(nombrePais)) return; // Si está vacío, no hace nada

            btnBuscar.Enabled = false;   // Desactiva el botón Buscar para que no hagan doble clic
            btnCancelar.Enabled = true;  // Activa el botón Cancelar

            _cts = new CancellationTokenSource(); // 

            try
            {
                // Lanza la cuenta regresiva en paralelo (no se espera aquí).
                var tareaCuenta = MostrarCuentaRegresivaAsync(tiempoBusquedaSegundos, _cts.Token);

                // Simula el tiempo de búsqueda real (espera 5 segundos)
                await Task.Delay(tiempoBusquedaSegundos * 1000, _cts.Token);


                var info = await _api.GetCountryInfoAsync(nombrePais, _cts.Token);

                // Muestra la información textual en el Label
                lblResultado.Text = info.Texto;

                // Descarga y muestra la imagen de la bandera en paralelo
                await Task.Run(() =>
                {
                    using var wc = new System.Net.WebClient();
                    _cts.Token.ThrowIfCancellationRequested(); // Si se canceló, detiene aquí
                    var img = Image.FromStream(wc.OpenRead(info.FlagUrl));
                    picBandera.Invoke(() => picBandera.Image = img); // Asigna la imagen al PictureBox
                }, _cts.Token);

                // Agrega el país al historial de búsquedas
                paisesBuscados.Add(info);

                // Ordena los países del historial por nombre antes de mostrar
                var paisesOrdenados = paisesBuscados
                    .OrderBy(p => p.Nombre ?? string.Empty)
                    .ToList();

                // Muestra el historial en el DataGridView
                dgvHistorial.AutoGenerateColumns = true;
                dgvHistorial.DataSource = null;
                dgvHistorial.DataSource = paisesOrdenados;

                // Oculta las columnas que no queremos mostrar en pantalla
                dgvHistorial.Columns["FlagUrl"].Visible = false;
                dgvHistorial.Columns["Texto"].Visible = false;
            }
            catch (OperationCanceledException)
            {
                // Esto se ejecuta si el usuario presionó "Cancelar"
                MessageBox.Show("Búsqueda cancelada.");
            }
            catch (Exception ex)
            {

                MessageBox.Show($"Error: {ex.Message}");
            }
            finally
            {
                // volvemos a habilitar los botones
                btnBuscar.Enabled = true;
                btnCancelar.Enabled = false;
            }
        }

        // Evento del botón Cancelar: simplemente cancela el token actual.
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}



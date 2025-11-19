using Microsoft.Web.WebView2.Core;
// Este código crea un navegador web simple utilizando WebView2 en una aplicación de Windows Forms.

namespace NavegadorDCU
{
    public partial class MainForm : Form
    {// Constructor del formulario principal
        public MainForm()
        {
            InitializeComponent(); // Inicializa los componentes del formulario
            InitializeBrowser(); // Inicializa el navegador WebView2
        }

        private async void InitializeBrowser() // Método para inicializar el navegador WebView2
        {// el await permite que la aplicación no se congele mientras se carga el navegador
            await webView.EnsureCoreWebView2Async(null);
            webView.CoreWebView2.Navigate("https://www.google.com");
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            txtUrl.Text = "https://www.google.com";
        }

        // Manejo del evento de clic del botón "Ir"
        private void BtnGo_Click(object sender, EventArgs e)
        {
            string input = txtUrl.Text.Trim();

            // Si está vacío, no hace nada
            if (string.IsNullOrWhiteSpace(input))
                return;

            // 1) Si ES una URL válida, pero sin http, lo agregamos
            if (Uri.TryCreate(input, UriKind.Absolute, out Uri? uriResult) == false)
            {
                // 2) Si NO es una URL válida → mandamos a Google Search
                string query = Uri.EscapeDataString(input);
                input = $"https://www.google.com/search?q={query}";
            }
            else
            {
                // Si la URL no tiene http/https, se lo agregamos
                if (!input.StartsWith("http://") && !input.StartsWith("https://"))
                {
                    input = "https://" + input;
                }
            }

            webView.CoreWebView2.Navigate(input);
        }

        // Eventos de Clic de los botones de navegación:

        private void txtUrl_KeyDown(object sender, KeyEventArgs e) // Manejo del evento KeyDown en el TextBox de URL, para detectar la tecla Enter
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;  // evita el sonido "ding"
                btnGo.PerformClick();       // simula un clic en el botón Go
            }
        }
        
        private void btnBack_Click(object sender, EventArgs e)
        {/
            if (webView.CanGoBack)
                webView.GoBack();
        }

        private void btnForward_Click(object sender, EventArgs e)
        {
            if (webView.CanGoForward)
                webView.GoForward();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            webView.Reload();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            webView.CoreWebView2.Navigate("https://www.google.com");
        }
    }
}


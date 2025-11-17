using Newtonsoft.Json;
using proyecto_v1.Modelos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto_v1
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void btn_ingresar_Click(object sender, EventArgs e)
        {
            string ipServidor = ConfiguracionApp.IpServidor;
            int puerto = ConfiguracionApp.PuertoServidor;

            try
            {
                LoginRequest loginData = new LoginRequest
                {
                    Usuario = txt_usuario.Text,
                    Password = txt_password.Text
                };

                ClientRequest request = new ClientRequest
                {
                    Comando = "LOGIN",
                    Payload = JsonConvert.SerializeObject(loginData)
                };

                string requestJson = JsonConvert.SerializeObject(request);

                // 3. Conectar, enviar y recibir
                using (TcpClient client = new TcpClient(ipServidor, puerto))
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
                {
                    writer.WriteLine(requestJson);

                    string responseJson = reader.ReadLine();

                    if (string.IsNullOrEmpty(responseJson))
                    {
                        MessageBox.Show("El servidor no respondió.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    ServerResponse response = JsonConvert.DeserializeObject<ServerResponse>(responseJson);
                    if (response.Exito)
                    {
                        Usuario usuarioLogueado = JsonConvert.DeserializeObject<Usuario>(response.Payload);

                        SesionUsuario.IniciarSesion(usuarioLogueado);
                        principal frmPrincipal = new principal();
                        frmPrincipal.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show(response.Mensaje, "Error de Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (SocketException sockEx)
            {
                MessageBox.Show($"No se pudo conectar al servidor ({ipServidor}:{puerto}). ¿Está el servidor encendido?\nError: {sockEx.Message}", "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btn_cancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

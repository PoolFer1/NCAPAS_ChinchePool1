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
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto_v1
{
    public partial class users_insertar : Form
    {
        private Usuario usuarioAEditar = null;

        public users_insertar()
        {
            InitializeComponent();
            this.Text = "Registrar Nuevo Usuario";
            btnGuardar.Text = "GUARDAR";
            btnCancelar.Click += (s, e) => this.Close();
        }
        public users_insertar(Usuario usuario)
        {
            InitializeComponent();
            this.usuarioAEditar = usuario; // Guardamos el usuario a editar
            this.Text = "Editar Usuario";
            btnGuardar.Text = "ACTUALIZAR";

            LlenarDatosParaEditar();

            btnCancelar.Click += (s, e) => this.Close();
        }

        private void LlenarDatosParaEditar()
        {
            txt_dedula.Text = usuarioAEditar.CI_USER;
            txt_nombres.Text = usuarioAEditar.NOMBRE_USER;
            txt_telefono.Text = usuarioAEditar.TELEFONO_USER;
            txt_usuario.Text = usuarioAEditar.USUARIO_USER;
            txt_password.Text = "";
            txt_password.PlaceholderText = "Dejar en blanco para no cambiar";
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            if (usuarioAEditar == null)
            {
                txt_dedula.Text = "";
                txt_nombres.Text = "";
                txt_telefono.Text = "";
                txt_usuario.Text = "";
                txt_password.Text = "";
                txt_password.PlaceholderText = "";
            }
            else
            {
                txt_password.Text = "";
            }
        }

        private void ProcesoGuardarNuevo()
        {
            InsertUsuarioRequest insertData = new InsertUsuarioRequest
            {
                CiUser = txt_dedula.Text,
                NombreUser = txt_nombres.Text,
                TelefonoUser = txt_telefono.Text,
                UsuarioUser = txt_usuario.Text,
                PasswordUser = txt_password.Text
            };

            ClientRequest request = new ClientRequest
            {
                Comando = "INSERT_USER",
                Payload = JsonConvert.SerializeObject(insertData)
            };

            EnviarSolicitud(request, "Error de validación");
        }

        private void ProcesoActualizar()
        {
            UpdateUsuarioRequest updateData = new UpdateUsuarioRequest
            {
                IdUser = this.usuarioAEditar.ID_USER, // ¡La clave!
                CiUser = txt_dedula.Text,
                NombreUser = txt_nombres.Text,
                TelefonoUser = txt_telefono.Text,
                UsuarioUser = txt_usuario.Text,
                PasswordUser = txt_password.Text // Se envía vacío si no se cambia
            };

            ClientRequest request = new ClientRequest
            {
                Comando = "UPDATE_USER",
                Payload = JsonConvert.SerializeObject(updateData)
            };

            EnviarSolicitud(request, "Error al actualizar");
        }

        private void EnviarSolicitud(ClientRequest request, string tituloError)
        {
            try
            {
                string ipServidor = ConfiguracionApp.IpServidor;
                int puerto = ConfiguracionApp.PuertoServidor;
                string requestJson = JsonConvert.SerializeObject(request);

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
                        MessageBox.Show(response.Mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.Close(); // Cerrar el formulario si todo salió bien
                    }
                    else
                    {
                        MessageBox.Show(response.Mensaje, tituloError, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (SocketException sockEx)
            {
                MessageBox.Show("No se pudo conectar al servidor: " + sockEx.Message, "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txt_dedula_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Ignora la tecla
            }
        }

        private void txt_telefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Ignora la tecla
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            // Validación (la misma para ambos modos)
            if (string.IsNullOrWhiteSpace(txt_dedula.Text) ||
                string.IsNullOrWhiteSpace(txt_nombres.Text) ||
                string.IsNullOrWhiteSpace(txt_usuario.Text))
            {
                MessageBox.Show("Cédula, Nombre y Usuario son obligatorios.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (usuarioAEditar == null && string.IsNullOrWhiteSpace(txt_password.Text))
            {
                MessageBox.Show("La Contraseña es obligatoria para usuarios nuevos.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (usuarioAEditar == null)
            {
                ProcesoGuardarNuevo();
            }
            else
            {
                ProcesoActualizar();
            }
        }
    }
}

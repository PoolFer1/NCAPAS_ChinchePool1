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
    public partial class usuarios : Form
    {
        public usuarios()
        {
            InitializeComponent();
        }
        private void usuarios_Load(object sender, EventArgs e)
        {
            CargarUsuarios();
        }

        private void CargarUsuarios()
        {
            string ipServidor = ConfiguracionApp.IpServidor;
            int puerto = ConfiguracionApp.PuertoServidor;

            try
            {
                ClientRequest request = new ClientRequest
                {
                    Comando = "GET_USERS",
                    Payload = null
                };

                string requestJson = JsonConvert.SerializeObject(request);

                using (TcpClient client = new TcpClient(ipServidor, puerto))
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
                {
                    writer.WriteLine(requestJson);

                    string responseJson = reader.ReadLine();
                    if (string.IsNullOrEmpty(responseJson)) return;

                    ServerResponse response = JsonConvert.DeserializeObject<ServerResponse>(responseJson);

                    if (response.Exito)
                    {
                        List<Usuario> lista = JsonConvert.DeserializeObject<List<Usuario>>(response.Payload);

                        dataGridView1.DataSource = lista;
                        dataGridView1.Columns["ID_USER"].HeaderText = "ID";
                        dataGridView1.Columns["CI_USER"].HeaderText = "CEDULA";
                        dataGridView1.Columns["NOMBRE_USER"].HeaderText = "NOMBRE";
                        dataGridView1.Columns["TELEFONO_USER"].HeaderText = "TELEFONO";
                        dataGridView1.Columns["USUARIO_USER"].HeaderText = "USUARIO";

                        dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    }
                    else
                    {
                        MessageBox.Show(response.Mensaje, "Error al cargar usuarios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (SocketException sockEx)
            {
                MessageBox.Show($"No se pudo conectar al servidor: {sockEx.Message}", "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Por favor, seleccione un usuario de la lista para eliminar.", "Ningún usuario seleccionado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Usuario usuarioSeleccionado = (Usuario)dataGridView1.CurrentRow.DataBoundItem;
            int idParaEliminar = usuarioSeleccionado.ID_USER;
            string nombreUsuario = usuarioSeleccionado.NOMBRE_USER;

            if (idParaEliminar == SesionUsuario.UsuarioActual.ID_USER)
            {
                MessageBox.Show("No puedes eliminar tu propio usuario mientras estás en sesión.", "Acción no permitida", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                $"¿Está seguro que desea eliminar permanentemente al usuario '{nombreUsuario}' (ID: {idParaEliminar})?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmacion == DialogResult.No)
            {
                return;
            }

            ClientRequest request = new ClientRequest
            {
                Comando = "DELETE_USER",
                Payload = JsonConvert.SerializeObject(idParaEliminar)
            };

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
                    if (string.IsNullOrEmpty(responseJson)) return;

                    ServerResponse response = JsonConvert.DeserializeObject<ServerResponse>(responseJson);

                    if (response.Exito)
                    {
                        MessageBox.Show(response.Mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarUsuarios();
                    }
                    else
                    {
                        MessageBox.Show(response.Mensaje, "Error al eliminar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void button3_Click(object sender, EventArgs e)
        {
            users_insertar frmInsertar = new users_insertar();
            frmInsertar.MdiParent = this.MdiParent; // 'this.MdiParent' es 'principal'
            frmInsertar.FormClosed += new FormClosedEventHandler(FormularioHijo_Cerrado);
            frmInsertar.Show();

        }

        private void FormularioHijo_Cerrado(object sender, FormClosedEventArgs e)
        {
            CargarUsuarios();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Por favor, seleccione un usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Usuario usuarioSeleccionado = (Usuario)dataGridView1.CurrentRow.DataBoundItem;
            users_insertar frmEditar = new users_insertar(usuarioSeleccionado);
            frmEditar.MdiParent = this.MdiParent;
            frmEditar.FormClosed += new FormClosedEventHandler(FormularioHijo_Cerrado);
            frmEditar.Show();

        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            CargarUsuarios();
        }
    }
}

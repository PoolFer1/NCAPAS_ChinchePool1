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
    public partial class productos_insert : Form
    {

        private Producto productoEditar = null;


        public productos_insert()
        {
            InitializeComponent();
            this.Text = "Registrar Producto";
            label10.Text = "GUARDAR";
        }

        public productos_insert(Producto prod)
        {
            InitializeComponent();
            this.productoEditar = prod; // Guardamos el producto
            this.Text = "Editar Producto";
            label10.Text = "ACTUALIZAR";
        }

        private void productos_insert_Load(object sender, EventArgs e)
        {
            CargarCategoriasCombo();
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDown;

            // Si estamos editando, llenamos los campos AHORA
            if (productoEditar != null)
            {
                LlenarDatos();
            }

        }

        private void SoloDecimales_KeyPress(object sender, KeyPressEventArgs e)
        {
            // 1. Permitir teclas de control (Backspace)
            if (char.IsControl(e.KeyChar))
            {
                return;
            }

            // 2. Permitir dígitos
            if (char.IsDigit(e.KeyChar))
            {
                return;
            }

            // 3. Permitir UN punto o coma decimal (según tu región)
            // Verificamos si es un punto '.' o una coma ','
            if ((e.KeyChar == '.') || (e.KeyChar == ','))
            {
                // Preguntamos si YA existe un punto o coma en el texto
                // Si ya existe, bloqueamos (Handled = true) para no tener "12.5.5"
                if ((sender as TextBox).Text.IndexOf('.') > -1 || (sender as TextBox).Text.IndexOf(',') > -1)
                {
                    e.Handled = true;
                }
                return; // Si no existía, dejamos pasar
            }

            // 4. Bloquear cualquier otro carácter
            e.Handled = true;
        }

        private void LlenarDatos()
        {
            txtCodigo.Text = productoEditar.CodigoProd.ToString();
            txtNombre.Text = productoEditar.NombreProd;
            txtPrecio.Text = productoEditar.PrecioProd.ToString();
            txtStock.Text = productoEditar.StockProd.ToString();
            dtpFecha.Value = productoEditar.FechaProd;
            cmbCategoria.Text = productoEditar.CategoriaProd;
        }


        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permite números y la tecla de borrado (Backspace)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Bloquea la tecla
            }
        }

        private void CargarCategoriasCombo()
        {
            try
            {
                ClientRequest req = new ClientRequest { Comando = "GET_CATEGORIES" };
                string respuesta = EnviarTrama(req);

                if (!string.IsNullOrEmpty(respuesta))
                {
                    ServerResponse response = JsonConvert.DeserializeObject<ServerResponse>(respuesta);
                    if (response.Exito)
                    {
                        List<string> categorias = JsonConvert.DeserializeObject<List<string>>(response.Payload);
                        cmbCategoria.DataSource = categorias;
                        cmbCategoria.SelectedIndex = -1; // Dejar vacío al inicio
                    }
                }
            }
            catch (Exception ex) { /* Manejo de error silencioso o log */ }
        }



        private string EnviarTrama(ClientRequest request)
        {
            try
            {
                string ip = ConfiguracionApp.IpServidor;
                int puerto = ConfiguracionApp.PuertoServidor;
                string jsonReq = JsonConvert.SerializeObject(request);

                using (TcpClient client = new TcpClient(ip, puerto))
                using (NetworkStream ns = client.GetStream())
                using (StreamReader reader = new StreamReader(ns, Encoding.UTF8))
                using (StreamWriter writer = new StreamWriter(ns, Encoding.UTF8) { AutoFlush = true })
                {
                    writer.WriteLine(jsonReq);
                    return reader.ReadLine();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de comunicación: " + ex.Message);
                return null;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void limpiar()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            cmbCategoria.SelectedIndex = -1;
            cmbCategoria.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            limpiar();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            if (productoEditar == null)
            {
                // MODO INSERTAR
                GuardarNuevo();
            }
            else
            {
                // MODO EDITAR
                GuardarEdicion();
            }
        }

        private void GuardarNuevo()
        {
            Producto nuevo = new Producto
            {
                CodigoProd = int.Parse(txtCodigo.Text), // Este se queda int
                NombreProd = txtNombre.Text,

                // CAMBIO IMPORTANTE: decimal.Parse
                PrecioProd = decimal.Parse(txtPrecio.Text),
                StockProd = decimal.Parse(txtStock.Text),

                FechaProd = dtpFecha.Value,
                CategoriaProd = cmbCategoria.Text,
                MovimientoProd = "ALTA"
            };

            EnviarPeticion("INSERT_PRODUCT", JsonConvert.SerializeObject(nuevo));
        }

        private void GuardarEdicion()
        {
            UpdateProductoRequest update = new UpdateProductoRequest
            {
                IdProd = productoEditar.IdProd,
                CodigoProd = int.Parse(txtCodigo.Text),
                NombreProd = txtNombre.Text,

                // CAMBIO:
                PrecioProd = decimal.Parse(txtPrecio.Text),
                StockProd = decimal.Parse(txtStock.Text),

                CategoriaProd = cmbCategoria.Text,
                FechaProd = dtpFecha.Value
            };

            EnviarPeticion("UPDATE_PRODUCT", JsonConvert.SerializeObject(update));
        }

        private void EnviarPeticion(string comando, string payload)
        {
            try
            {
                ClientRequest req = new ClientRequest { Comando = comando, Payload = payload };
                string ip = ConfiguracionApp.IpServidor;
                int puerto = ConfiguracionApp.PuertoServidor;
                string jsonReq = JsonConvert.SerializeObject(req);

                using (TcpClient client = new TcpClient(ip, puerto))
                using (NetworkStream ns = client.GetStream())
                using (StreamReader reader = new StreamReader(ns, Encoding.UTF8))
                using (StreamWriter writer = new StreamWriter(ns, Encoding.UTF8) { AutoFlush = true })
                {
                    writer.WriteLine(jsonReq);
                    string resp = reader.ReadLine();
                    if (!string.IsNullOrEmpty(resp))
                    {
                        ServerResponse response = JsonConvert.DeserializeObject<ServerResponse>(resp);
                        if (response.Exito)
                        {
                            MessageBox.Show(response.Mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Error: " + response.Mensaje);
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error conexión: " + ex.Message); }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Complete campos obligatorios");
                return false;
            }
            return true;
        }

        private void txtPrecio_KeyPress(object sender, KeyPressEventArgs e)
        {
            SoloDecimales_KeyPress(sender, e);
        }

        private void txtStock_KeyPress(object sender, KeyPressEventArgs e)
        {
            SoloDecimales_KeyPress(sender, e);
        }

        private void txtCodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            SoloNumeros_KeyPress(sender, e);
        }
    }
}

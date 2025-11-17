using System;
using System.Collections.Generic;
using System.Windows.Forms;
using proyecto_v1.Modelos;
using proyecto_v1.Networking;
using Newtonsoft.Json;

namespace proyecto_v1
{
    public partial class transacciones_insert : Form
    {
        private string _tipoMovimiento; // "INGRESO" o "EGRESO"
        private List<dynamic> _tipos;
        private List<dynamic> _cuentas;

        public transacciones_insert(string tipoMovimiento = "INGRESO")
        {
            InitializeComponent();
            _tipoMovimiento = tipoMovimiento;
            label7.Text = tipoMovimiento == "INGRESO" ? "REGISTRAR INGRESO" : "REGISTRAR EGRESO";
        }

        private void transacciones_insert_Load(object sender, EventArgs e)
        {
            CargarTipos();
            CargarCuentas();
        }

        private void CargarCuentas()
        {
            try
            {
                var creq = new ClientRequest { Comando = "GET_BANK_ACCOUNTS", Payload = "" };
                var resp = ServerClient.Send(creq);
                if (resp?.Exito == true)
                {
                    string payload = resp.Payload ?? "";
                    _cuentas = JsonConvert.DeserializeObject<List<dynamic>>(payload);
                    
                    if (_cuentas != null && _cuentas.Count > 0)
                    {
                        cmbCuenta.DataSource = new List<dynamic>(_cuentas);
                        cmbCuenta.DisplayMember = "Cliente";
                        cmbCuenta.ValueMember = "IdCuenta";
                        if (cmbCuenta.Items.Count > 0)
                        {
                            cmbCuenta.SelectedIndex = 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar cuentas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarTipos()
        {
            try
            {
                var creq = new ClientRequest { Comando = "GET_TIPOS_TRANSACCION", Payload = "" };
                var resp = ServerClient.Send(creq);
                if (resp?.Exito == true)
                {
                    string payload = resp.Mensaje ?? "";
                    _tipos = JsonConvert.DeserializeObject<List<dynamic>>(payload);
                    
                    if (_tipos != null && _tipos.Count > 0)
                    {
                        cmbTipo.DataSource = new List<dynamic>(_tipos);
                        cmbTipo.DisplayMember = "Nombre";
                        cmbTipo.ValueMember = "IdTipo";
                        if (cmbTipo.Items.Count > 0)
                        {
                            cmbTipo.SelectedIndex = 0;
                        }
                    }
                    else
                    {
                        MessageBox.Show("No hay tipos de transacción disponibles.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Error al cargar tipos: " + (resp?.Mensaje ?? "Error desconocido"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar tipos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtValor.Text) || string.IsNullOrWhiteSpace(txtDescripcion.Text))
                {
                    MessageBox.Show("Por favor completa todos los campos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtValor.Text, out decimal valor))
                {
                    MessageBox.Show("Valor inválido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbTipo.SelectedValue == null)
                {
                    MessageBox.Show("Por favor selecciona un tipo de transacción.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int tipoId = 0;
                if (!int.TryParse(cmbTipo.SelectedValue.ToString(), out tipoId))
                {
                    MessageBox.Show("Tipo de transacción inválido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbCuenta.SelectedValue == null)
                {
                    MessageBox.Show("Por favor selecciona una cuenta.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int idCuenta = 0;
                if (!int.TryParse(cmbCuenta.SelectedValue.ToString(), out idCuenta))
                {
                    MessageBox.Show("Cuenta inválida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var payloadObj = new
                {
                    Valor = valor,
                    TipoId = tipoId,
                    Descripcion = txtDescripcion.Text.Trim(),
                    Fecha = dtpFecha.Value,
                    IdCuenta = idCuenta
                };

                var creq = new ClientRequest
                {
                    Comando = _tipoMovimiento == "INGRESO" ? "INSERT_INGRESO" : "INSERT_EGRESO",
                    Payload = JsonConvert.SerializeObject(payloadObj)
                };

                var resp = ServerClient.Send(creq);
                if (resp == null)
                {
                    MessageBox.Show("No hubo respuesta del servidor.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(resp.Mensaje ?? "Sin respuesta", resp.Exito == true ? "Éxito" : "Error", MessageBoxButtons.OK, resp.Exito == true ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                if (resp.Exito == true)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtValor.Text = string.Empty;
            txtDescripcion.Text = string.Empty;
            dtpFecha.Value = DateTime.Today;
            if (cmbTipo.Items.Count > 0) cmbTipo.SelectedIndex = 0;
            if (cmbCuenta.Items.Count > 0) cmbCuenta.SelectedIndex = 0;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}

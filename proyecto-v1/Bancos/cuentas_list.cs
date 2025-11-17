using System;
using System.Collections.Generic;
using System.Windows.Forms;
using proyecto_v1.Modelos;
using proyecto_v1.Networking;
using Newtonsoft.Json;

namespace proyecto_v1
{
    public partial class cuentas_list : Form
    {
        public cuentas_list()
        {
            InitializeComponent();
            this.Load += Cuentas_list_Load;
            btnRefrescar.Click += BtnRefrescar_Click;
            btnNuevo.Click += BtnNuevo_Click;
            dgvCuentas.SelectionChanged += DgvCuentas_SelectionChanged;
            // Conectar los handlers de click para editar/eliminar
            btnEditar.Click += BtnEditar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            // Inicialmente ocultar el grid y los botones de edición/elim.
            dgvCuentas.Visible = false;
            btnEditar.Visible = false;
            btnEliminar.Visible = false;
        }

        private void DgvCuentas_SelectionChanged(object? sender, EventArgs e)
        {
            var has = dgvCuentas.CurrentRow != null;
            btnEditar.Enabled = has;
            btnEliminar.Enabled = has;
        }

        private void Cuentas_list_Load(object? sender, EventArgs e)
        {
            CargarCuentas();
        }

        private void BtnRefrescar_Click(object? sender, EventArgs e)
        {
            // Al presionar "Ver reporte" mostramos/ocultamos la tabla y los botones
            try
            {
                if (!dgvCuentas.Visible)
                {
                    // Cargar datos y mostrar la tabla ocupando casi media pantalla
                    CargarCuentas();
                    // Ajustes de tamaño/posición para dejar la tabla en la mitad de la pantalla
                    var clientW = this.ClientSize.Width;
                    var clientH = this.ClientSize.Height;
                    dgvCuentas.Left = 8;
                    dgvCuentas.Width = Math.Max(200, clientW - 16);
                    // Quitar Dock para posicionarlo manualmente y bajarlo varios "saltos" (≈160px)
                    dgvCuentas.Dock = System.Windows.Forms.DockStyle.None;
                    dgvCuentas.Top = panelButtons.Bottom + 160;
                    dgvCuentas.Height = Math.Max(120, clientH / 2);
                    dgvCuentas.Visible = true;

                    // Mostrar botones Modificar/Eliminar justo debajo de la tabla
                    btnEditar.Visible = true;
                    btnEliminar.Visible = true;
                    btnEditar.Enabled = false;
                    btnEliminar.Enabled = false;

                    // Posicionar los botones
                    var btnTop = dgvCuentas.Bottom + 8;
                    btnEditar.Top = btnTop;
                    btnEliminar.Top = btnTop;
                    // Colocar a la izquierda de la tabla
                    btnEditar.Left = dgvCuentas.Left + 8;
                    btnEliminar.Left = btnEditar.Right + 8;
                }
                else
                {
                    // Si ya está visible, ocultarlo
                    dgvCuentas.Visible = false;
                    btnEditar.Visible = false;
                    btnEliminar.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al mostrar reporte: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnNuevo_Click(object? sender, EventArgs e)
        {
            // Abrir formulario de creación como MDI child (no modal), igual que productos
            try
            {
                var frm = new cuentas_insert();
                if (this.MdiParent != null) frm.MdiParent = this.MdiParent;
                frm.FormClosed += (s, args) => CargarCuentas();
                frm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir formulario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEditar_Click(object? sender, EventArgs e)
        {
            if (dgvCuentas.CurrentRow == null) return;
            // Cuando el DataGridView está ligado a un DataTable, el DataBoundItem es DataRowView
            var drv = dgvCuentas.CurrentRow.DataBoundItem as System.Data.DataRowView;
            if (drv == null) return;

            try
            {
                var dict = new System.Collections.Generic.Dictionary<string, object?>();
                foreach (System.Data.DataColumn col in drv.Row.Table.Columns)
                {
                    dict[col.ColumnName] = drv.Row[col] is DBNull ? null : drv.Row[col];
                }

                using var frm = new cuentas_insert(dict);
                var dr = frm.ShowDialog();
                if (dr == DialogResult.OK)
                {
                    // cuentas_insert already performs the update/insert. Just refresh the list.
                    CargarCuentas();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al preparar edición: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (dgvCuentas.CurrentRow == null) return;
            var drv = dgvCuentas.CurrentRow.DataBoundItem as System.Data.DataRowView;
            if (drv == null) return;
            // Buscar columna IdCuenta (puede tener distinto nombre según payload)
            if (!drv.Row.Table.Columns.Contains("IdCuenta"))
            {
                MessageBox.Show("No se encontró el identificador de la cuenta para eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(drv.Row["IdCuenta"]?.ToString(), out var id))
            {
                MessageBox.Show("Id de cuenta inválido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var confirm = MessageBox.Show("Confirma eliminar la cuenta seleccionada?", "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            var req = new proyecto_v1.Modelos.ClientRequest { Comando = "DELETE_BANK_ACCOUNT", Payload = id.ToString() };
            var resp = ServerClient.Send(req);
            if (resp != null && resp.Exito)
            {
                CargarCuentas();
            }
            else
            {
                MessageBox.Show(resp?.Mensaje ?? "Error al eliminar cuenta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarCuentas()
        {
            try
            {
                var creq = new ClientRequest { Comando = "GET_BANK_ACCOUNTS", Payload = "" };
                var resp = ServerClient.Send(creq);
                if (!resp.Exito)
                {
                    MessageBox.Show(resp.Mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Deserializar dinámicamente y convertir a DataTable para binding limpio
                var arr = Newtonsoft.Json.Linq.JArray.Parse(resp.Payload);
                var list = arr.ToObject<System.Collections.Generic.List<System.Collections.Generic.Dictionary<string, object>>>() ?? new System.Collections.Generic.List<System.Collections.Generic.Dictionary<string, object>>();

                var dt = new System.Data.DataTable();
                // Build columns from first item (if exists)
                if (list.Count > 0)
                {
                    foreach (var k in list[0].Keys)
                    {
                        dt.Columns.Add(k, typeof(string));
                    }
                }
                // Ensure common columns exist (Cuenta, Cliente, Descripcion)
                if (!dt.Columns.Contains("NumeroCuenta")) dt.Columns.Add("NumeroCuenta", typeof(string));
                if (!dt.Columns.Contains("Cliente")) dt.Columns.Add("Cliente", typeof(string));
                if (!dt.Columns.Contains("Descripcion")) dt.Columns.Add("Descripcion", typeof(string));

                foreach (var dict in list)
                {
                    var row = dt.NewRow();
                        foreach (var col in dt.Columns)
                        {
                            var name = ((System.Data.DataColumn)col).ColumnName;
                            if (dict.ContainsKey(name)) row[name] = dict[name]?.ToString() ?? string.Empty;
                            else row[name] = string.Empty;
                        }
                    dt.Rows.Add(row);
                }

                dgvCuentas.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar cuentas: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using proyecto_v1.Modelos;
using proyecto_v1.Networking;
using Newtonsoft.Json;

namespace proyecto_v1
{
    public partial class asiento_contable_list : Form
    {
        public asiento_contable_list()
        {
            InitializeComponent();
        }

        private void asiento_contable_list_Load(object sender, EventArgs e)
        {
            CargarTransacciones();
        }

        private void CargarTransacciones()
        {
            try
            {
                ClientRequest request = new ClientRequest { Comando = "GET_TRANSACCIONES_REPORTE" };
                ServerResponse response = ServerClient.Send(request);

                if (response.Exito && response.Mensaje != null)
                {
                    List<dynamic> transacciones = JsonConvert.DeserializeObject<List<dynamic>>(response.Mensaje);

                    DataTable dt = new DataTable();
                    dt.Columns.Add("IdDet", typeof(int));
                    dt.Columns.Add("Fecha", typeof(string));
                    dt.Columns.Add("Tipo", typeof(string));
                    dt.Columns.Add("Valor", typeof(string));
                    dt.Columns.Add("Descripcion", typeof(string));

                    if (transacciones != null)
                    {
                        foreach (dynamic transaccion in transacciones)
                        {
                            dt.Rows.Add(
                                (int)transaccion["IdDet"],
                                Convert.ToString(transaccion["Fecha"]),
                                Convert.ToString(transaccion["Tipo"]),
                                Convert.ToString(transaccion["Valor"]),
                                Convert.ToString(transaccion["Descripcion"])
                            );
                        }
                    }

                    dgvTransacciones.DataSource = dt;
                    dgvTransacciones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                    dgvTransacciones.Visible = true;
                    panelBtnEliminar.Visible = true;
                }
                else
                {
                    MessageBox.Show("Error al cargar transacciones: " + (response.Mensaje ?? "Error desconocido"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvTransacciones.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvTransacciones.SelectedRows[0];
                int idDet = (int)row.Cells["IdDet"].Value;

                if (MessageBox.Show("¿Desea eliminar esta transacción?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    try
                    {
                        var payloadObj = new { IdDet = idDet };
                        ClientRequest request = new ClientRequest
                        {
                            Comando = "DELETE_TRANSACCION",
                            Payload = JsonConvert.SerializeObject(payloadObj)
                        };

                        ServerResponse response = ServerClient.Send(request);

                        if (response.Exito)
                        {
                            MessageBox.Show("Transacción eliminada exitosamente");
                            CargarTransacciones();
                        }
                        else
                        {
                            MessageBox.Show("Error: " + (response.Mensaje ?? "Error desconocido"));
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione una transacción para eliminar");
            }
        }
    }
}

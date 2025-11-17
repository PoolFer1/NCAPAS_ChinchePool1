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
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace proyecto_v1
{
    public partial class productos_list : Form
    {
        private List<Producto> listaTotalProductos = new List<Producto>();
        private bool estaReseteando = false;

        public productos_list()
        {
            InitializeComponent();
        }

        private void productos_list_Load(object sender, EventArgs e)
        {
            ConfigurarCombos();
            CargarProductos();
        }

        private void ConfigurarCombos()
        {
            cmbTipoMovimiento.Items.Clear();
            cmbTipoMovimiento.Items.Add("TODOS");
            cmbTipoMovimiento.Items.Add("ALTA");
            cmbTipoMovimiento.Items.Add("BAJA");
            cmbTipoMovimiento.SelectedIndex = 0;
            cmbTipoMovimiento.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void LlenarComboCategorias()
        {
            if (listaTotalProductos == null) return;
            var categorias = listaTotalProductos
                             .Select(p => p.CategoriaProd)
                             .Distinct()
                             .Where(c => !string.IsNullOrEmpty(c))
                             .OrderBy(c => c)
                             .ToList();
            cmbCategoria.Items.Clear();
            cmbCategoria.Items.Add("TODAS");
            foreach (var cat in categorias)
            {
                cmbCategoria.Items.Add(cat);
            }
            if (cmbCategoria.Items.Count > 0)
            {
                cmbCategoria.SelectedIndex = 0;
            }
        }

        private void CargarProductos()
        {
            try
            {
                ClientRequest request = new ClientRequest
                {
                    Comando = "GET_PRODUCTS",
                    Payload = null
                };
                string requestJson = JsonConvert.SerializeObject(request);
                string ipServidor = ConfiguracionApp.IpServidor;
                int puerto = ConfiguracionApp.PuertoServidor;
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
                        if (response.Payload == null || response.Payload.ToString() == "null")
                        {
                            dataGridView2.DataSource = null;
                            return;
                        }
                        listaTotalProductos = JsonConvert.DeserializeObject<List<Producto>>(response.Payload.ToString());
                        dataGridView2.DataSource = null; // Limpia previa
                        dataGridView2.DataSource = listaTotalProductos;
                        DarFormatoGrid();

                        // 7. Llenar combo (si tienes este método)
                        LlenarComboCategorias(); 
                    }
                    else
                    {
                        MessageBox.Show("El servidor respondió con error: " + response.Mensaje);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
            }
        }

        private void AplicarFiltros()
        {
            if (listaTotalProductos == null || listaTotalProductos.Count == 0) return;

            var resultado = listaTotalProductos.AsEnumerable();

            // --- FILTRO 1: NOMBRE ---
            if (!string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                resultado = resultado.Where(p => p.NombreProd != null &&
                                                 p.NombreProd.ToLower().Contains(txtNombre.Text.ToLower()));
            }

            // --- FILTRO 2: CATEGORÍA ---
            if (cmbCategoria.SelectedIndex > 0)
            {
                string cat = cmbCategoria.SelectedItem.ToString();
                resultado = resultado.Where(p => p.CategoriaProd == cat);
            }

            // --- FILTRO 3: MOVIMIENTO ---
            if (cmbTipoMovimiento.SelectedIndex > 0)
            {
                string mov = cmbTipoMovimiento.SelectedItem.ToString();
                resultado = resultado.Where(p => p.MovimientoProd == mov);
            }

            // --- FILTRO 4: FECHA (LA SOLUCIÓN) ---
            if (dateTimePicker.Checked)
            {
                resultado = resultado.Where(p => p.FechaProd.Date == dateTimePicker.Value.Date);
            }

            // Actualizar Grid
            dataGridView2.DataSource = null;
            dataGridView2.DataSource = resultado.ToList();
            DarFormatoGrid();
        }

        private void DarFormatoGrid()
        {
            if (dataGridView2.Columns.Count > 0)
            {
                dataGridView2.Columns["IdProd"].HeaderText = "ID";
                dataGridView2.Columns["CodigoProd"].HeaderText = "CODIGO";
                dataGridView2.Columns["NombreProd"].HeaderText = "DETALLE";
                dataGridView2.Columns["PrecioProd"].HeaderText = "PRECIO";
                dataGridView2.Columns["StockProd"].HeaderText = "STOCK";
                dataGridView2.Columns["FechaProd"].HeaderText = "FECHA";
                dataGridView2.Columns["CategoriaProd"].HeaderText = "CATEGORIA";
                dataGridView2.Columns["MovimientoProd"].HeaderText = "MOVIMIENTO";

                // Formato de moneda para el precio
                dataGridView2.Columns["PrecioProd"].DefaultCellStyle.Format = "C2";

                dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (estaReseteando) return; // Si estamos limpiando, no hagas nada

            // 1. Activamos la bandera para limpiar los otros sin disparar eventos
            estaReseteando = true;

            // 2. Limpiamos los OTROS filtros
            if (cmbCategoria.Items.Count > 0) cmbCategoria.SelectedIndex = 0; // Poner en TODAS
            if (cmbTipoMovimiento.Items.Count > 0) cmbTipoMovimiento.SelectedIndex = 0; // Poner en TODOS
            dateTimePicker.Checked = false; // Desactivar fecha

            // 3. Apagamos la bandera
            estaReseteando = false;

            // 4. Filtramos SOLO por nombre
            AplicarFiltros();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            productos_insert frmProductosInsert = new productos_insert();
            frmProductosInsert.MdiParent = this.MdiParent; // 'this' es el formulario 'principal'
            frmProductosInsert.FormClosed += (s, args) => CargarProductos();
            frmProductosInsert.Show();
        }

        private void cmbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (estaReseteando) return;

            estaReseteando = true;

            // Limpiamos los OTROS
            txtNombre.Clear(); // Borrar nombre
            if (cmbTipoMovimiento.Items.Count > 0) cmbTipoMovimiento.SelectedIndex = 0;
            dateTimePicker.Checked = false;

            estaReseteando = false;

            AplicarFiltros();
        }

        private void cmbTipoMovimiento_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (estaReseteando) return;

            estaReseteando = true;

            // Limpiamos los OTROS
            txtNombre.Clear();
            if (cmbCategoria.Items.Count > 0) cmbCategoria.SelectedIndex = 0;
            dateTimePicker.Checked = false;

            estaReseteando = false;

            AplicarFiltros();
        }

        private void dateTimePicker_ValueChanged(object sender, EventArgs e)
        {
            if (estaReseteando) return;

            // Solo limpiamos los otros si el usuario ACTIVÓ la casilla de fecha
            if (dateTimePicker.Checked)
            {
                estaReseteando = true;

                txtNombre.Clear();
                if (cmbCategoria.Items.Count > 0) cmbCategoria.SelectedIndex = 0;
                if (cmbTipoMovimiento.Items.Count > 0) cmbTipoMovimiento.SelectedIndex = 0;

                estaReseteando = false;
            }

            AplicarFiltros();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ConfigurarCombos();
            CargarProductos();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // 1. Validar selección
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Por favor, seleccione un producto para eliminar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Obtener datos
            Producto prodSeleccionado = (Producto)dataGridView2.CurrentRow.DataBoundItem;
            int idProd = prodSeleccionado.IdProd;
            string nombreProd = prodSeleccionado.NombreProd;

            // 3. Confirmación
            DialogResult confirmacion = MessageBox.Show(
                $"¿Está seguro de eliminar el producto '{nombreProd}'?\nEsta acción es permanente.",
                "Confirmar Eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                EliminarProductoServidor(idProd);
            }
        }

        private void EliminarProductoServidor(int id)
        {
            try
            {
                // Preparar petición
                DeleteProductoRequest delData = new DeleteProductoRequest { IdProd = id };

                ClientRequest request = new ClientRequest
                {
                    Comando = "DELETE_PRODUCT",
                    Payload = JsonConvert.SerializeObject(delData)
                };

                // Configurar conexión
                string ip = ConfiguracionApp.IpServidor;
                int puerto = ConfiguracionApp.PuertoServidor;
                string jsonReq = JsonConvert.SerializeObject(request);

                // Enviar
                using (TcpClient client = new TcpClient(ip, puerto))
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                using (StreamWriter writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true })
                {
                    writer.WriteLine(jsonReq);
                    string responseJson = reader.ReadLine();

                    if (!string.IsNullOrEmpty(responseJson))
                    {
                        ServerResponse response = JsonConvert.DeserializeObject<ServerResponse>(responseJson);
                        if (response.Exito)
                        {
                            MessageBox.Show(response.Mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // 4. Recargar la lista para ver los cambios
                            CargarProductos();
                        }
                        else
                        {
                            MessageBox.Show("Error: " + response.Mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 1. Validar selección
            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto para editar.");
                return;
            }

            // 2. Obtener objeto
            Producto prodSelec = (Producto)dataGridView2.CurrentRow.DataBoundItem;

            // 3. Abrir formulario en MODO EDICIÓN (pasando el producto)
            productos_insert frm = new productos_insert(prodSelec);

            // Si usas MDI:
            if (this.MdiParent != null)
                frm.MdiParent = this.MdiParent;
            frm.FormClosed += (s, args) => CargarProductos();
            frm.Show();
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            // 1. VALIDACIÓN: Verificar que existan datos para exportar
            if (dataGridView2.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. CONFIGURACIÓN DEL ARCHIVO DE SALIDA
            SaveFileDialog savefile = new SaveFileDialog();
            savefile.FileName = string.Format("Reporte_Productos_{0}.pdf", DateTime.Now.ToString("ddMMyyyy_HHmm"));
            savefile.Filter = "PDF Files (*.pdf)|*.pdf";

            if (savefile.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Márgenes: izquierda, derecha, arriba, abajo
                    Document pdfDoc = new Document(PageSize.LETTER.Rotate(), 10f, 10f, 20f, 20f);
                    using (FileStream stream = new FileStream(savefile.FileName, FileMode.Create))
                    {
                        PdfWriter.GetInstance(pdfDoc, stream);
                        pdfDoc.Open();

                        // Título Principal
                        Paragraph titulo = new Paragraph("REPORTE DE PRODUCTOS", FontFactory.GetFont("Arial", 18, iTextSharp.text.Font.BOLD));
                        titulo.Alignment = Element.ALIGN_CENTER;
                        pdfDoc.Add(titulo);

                        // Fecha de Emisión (Alineada a la derecha)
                        Paragraph fechaEmision = new Paragraph("Fecha de emisión: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"), FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.ITALIC));
                        fechaEmision.Alignment = Element.ALIGN_RIGHT;
                        fechaEmision.SpacingAfter = 10f; // Espacio después de la fecha
                        pdfDoc.Add(fechaEmision);

                        // AGREGAR EL USUARIO
                        string nombreUsuario = SesionUsuario.UsuarioActual.NOMBRE_USER ?? "---"; // Evita error si es nulo
                        Paragraph usuarioParrafo = new Paragraph("Generado por: " + nombreUsuario, FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.ITALIC));
                        usuarioParrafo.Alignment = Element.ALIGN_RIGHT; // Alineado a la derecha igual que la fecha
                        usuarioParrafo.SpacingAfter = 20f; // Aquí damos el espacio antes de la tabla
                        pdfDoc.Add(usuarioParrafo);

                        // Lista de columnas a EXCLUIR de la tabla visual
                        var columnasExcluidas = new List<string> { "FechaProd", "MovimientoProd" };

                        // Calcular columnas visibles reales
                        int columnasVisibles = 0;
                        foreach (DataGridViewColumn col in dataGridView2.Columns)
                        {
                            if (!columnasExcluidas.Contains(col.Name) && col.Visible)
                            {
                                columnasVisibles++;
                            }
                        }

                        PdfPTable pdfTable = new PdfPTable(columnasVisibles);
                        pdfTable.WidthPercentage = 100; // Ocupar todo el ancho

                        // A. ENCABEZADOS DE LA TABLA
                        foreach (DataGridViewColumn col in dataGridView2.Columns)
                        {
                            if (columnasExcluidas.Contains(col.Name) || !col.Visible) continue;

                            PdfPCell cell = new PdfPCell(new Phrase(col.HeaderText, FontFactory.GetFont("Arial", 10, iTextSharp.text.Font.BOLD)));
                            cell.BackgroundColor = new BaseColor(230, 230, 230); // Gris claro
                            cell.HorizontalAlignment = Element.ALIGN_CENTER;
                            cell.PaddingTop = 5f;
                            cell.PaddingBottom = 5f;
                            pdfTable.AddCell(cell);
                        }

                        // B. DATOS DE LA TABLA (FILAS)
                        foreach (DataGridViewRow row in dataGridView2.Rows)
                        {
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                // Ignorar columnas excluidas u ocultas
                                if (columnasExcluidas.Contains(cell.OwningColumn.Name) || !cell.OwningColumn.Visible) continue;

                                string valorTexto = "";
                                int alineacion = Element.ALIGN_LEFT; // Alineación por defecto

                                if (cell.Value != null)
                                {
                                    // --- LÓGICA PARA EL PRECIO (Formato Dólar) ---
                                    if (cell.OwningColumn.Name == "PrecioProd")
                                    {
                                        if (decimal.TryParse(cell.Value.ToString(), out decimal precio))
                                        {
                                            // Formato: $ 1,200.50
                                            valorTexto = "$ " + precio.ToString("N2");
                                            alineacion = Element.ALIGN_RIGHT; // Precios a la derecha se ven mejor
                                        }
                                        else
                                        {
                                            valorTexto = cell.Value.ToString();
                                        }
                                    }
                                    // --- LÓGICA PARA OTROS DATOS ---
                                    else
                                    {
                                        valorTexto = cell.Value.ToString();
                                        alineacion = Element.ALIGN_CENTER;
                                    }
                                }

                                // Crear la celda con el dato formateado
                                PdfPCell pdfCell = new PdfPCell(new Phrase(valorTexto, FontFactory.GetFont("Arial", 9)));
                                pdfCell.HorizontalAlignment = alineacion;
                                pdfCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                                pdfCell.Padding = 4f;
                                pdfTable.AddCell(pdfCell);
                            }
                        }

                        // Agregar tabla al documento y cerrar
                        pdfDoc.Add(pdfTable);
                        pdfDoc.Close();
                        stream.Close();
                    }

                    // Mensaje de éxito
                    MessageBox.Show("El reporte PDF se ha generado exitosamente.", "Proceso Terminado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ocurrió un error al exportar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}

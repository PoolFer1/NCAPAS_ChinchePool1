namespace proyecto_v1
{
    partial class cuentas_list
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvCuentas;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Panel panelButtons;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvCuentas = new System.Windows.Forms.DataGridView();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnRefrescar = new System.Windows.Forms.Button();
            this.panelButtons = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCuentas)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvCuentas
            // 
            this.dgvCuentas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCuentas.Dock = System.Windows.Forms.DockStyle.None;
            this.dgvCuentas.Location = new System.Drawing.Point(8, 80);
            this.dgvCuentas.Name = "dgvCuentas";
            this.dgvCuentas.Size = new System.Drawing.Size(768, 300);
            this.dgvCuentas.TabIndex = 0;
            // 
            // panelButtons
            // 
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelButtons.Height = 64;
            this.panelButtons.Controls.Add(this.btnNuevo);
            this.panelButtons.Controls.Add(this.btnRefrescar);
            this.panelButtons.Padding = new System.Windows.Forms.Padding(8);
            // 
            // btnNuevo (Crear)
            // 
            this.btnNuevo.Location = new System.Drawing.Point(10, 16);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(180, 36);
            this.btnNuevo.TabIndex = 1;
            this.btnNuevo.Text = "CREAR";
            this.btnNuevo.UseVisualStyleBackColor = true;
            // 
            // btnEditar (Modificar)
            // 
            this.btnEditar.Location = new System.Drawing.Point(8, 392);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(140, 36);
            this.btnEditar.TabIndex = 2;
            this.btnEditar.Text = "MODIFICAR";
            this.btnEditar.UseVisualStyleBackColor = true;
            this.btnEditar.Enabled = false;
            this.btnEditar.Visible = false;
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(160, 392);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(140, 36);
            this.btnEliminar.TabIndex = 3;
            this.btnEliminar.Text = "ELIMINAR";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Enabled = false;
            this.btnEliminar.Visible = false;
            // 
            // btnRefrescar (Ver Cuentas)
            // 
            this.btnRefrescar.Location = new System.Drawing.Point(580, 16);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(196, 36);
            this.btnRefrescar.TabIndex = 4;
            this.btnRefrescar.Text = "VER REPORTE";
            this.btnRefrescar.UseVisualStyleBackColor = true;
            // 
            // cuentas_list
            // 
            this.ClientSize = new System.Drawing.Size(784, 441);
            this.Controls.Add(this.panelButtons);
            // Añadir los botones de reporte al formulario (fuera del panel superior)
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.dgvCuentas);
            this.Name = "cuentas_list";
            this.Text = "Cuentas Bancarias";
            ((System.ComponentModel.ISupportInitialize)(this.dgvCuentas)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}

namespace proyecto_v1
{
    partial class asiento_contable_list
    {
        private System.ComponentModel.IContainer components = null;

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
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnVerReporte = new System.Windows.Forms.Button();
            this.dgvTransacciones = new System.Windows.Forms.DataGridView();
            this.panelBtnEliminar = new System.Windows.Forms.Panel();
            this.btnEliminar = new System.Windows.Forms.Button();

            this.panelButtons.SuspendLayout();
            this.panelBtnEliminar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransacciones)).BeginInit();
            this.SuspendLayout();

            // panelButtons
            this.panelButtons.BackColor = System.Drawing.Color.Gainsboro;
            this.panelButtons.Controls.Add(this.btnVerReporte);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelButtons.Location = new System.Drawing.Point(0, 0);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(800, 64);
            this.panelButtons.TabIndex = 0;

            // btnVerReporte
            this.btnVerReporte.BackgroundImage = null;
            this.btnVerReporte.Location = new System.Drawing.Point(15, 15);
            this.btnVerReporte.Name = "btnVerReporte";
            this.btnVerReporte.Size = new System.Drawing.Size(196, 36);
            this.btnVerReporte.TabIndex = 0;
            this.btnVerReporte.Text = "VER REPORTE";
            this.btnVerReporte.UseVisualStyleBackColor = true;

            // dgvTransacciones
            this.dgvTransacciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTransacciones.Location = new System.Drawing.Point(10, 80);
            this.dgvTransacciones.Name = "dgvTransacciones";
            this.dgvTransacciones.ReadOnly = true;
            this.dgvTransacciones.RowTemplate.Height = 25;
            this.dgvTransacciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTransacciones.Size = new System.Drawing.Size(780, 320);
            this.dgvTransacciones.TabIndex = 1;
            this.dgvTransacciones.Visible = false;

            // panelBtnEliminar
            this.panelBtnEliminar.BackColor = System.Drawing.Color.Gainsboro;
            this.panelBtnEliminar.Controls.Add(this.btnEliminar);
            this.panelBtnEliminar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBtnEliminar.Location = new System.Drawing.Point(0, 430);
            this.panelBtnEliminar.Name = "panelBtnEliminar";
            this.panelBtnEliminar.Size = new System.Drawing.Size(800, 50);
            this.panelBtnEliminar.TabIndex = 2;
            this.panelBtnEliminar.Visible = false;

            // btnEliminar
            this.btnEliminar.Location = new System.Drawing.Point(15, 10);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(100, 30);
            this.btnEliminar.TabIndex = 0;
            this.btnEliminar.Text = "ELIMINAR";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            // asiento_contable_list
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(800, 480);
            this.Controls.Add(this.dgvTransacciones);
            this.Controls.Add(this.panelBtnEliminar);
            this.Controls.Add(this.panelButtons);
            this.MdiParent = null;
            this.Name = "asiento_contable_list";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Asiento Contable";
            this.Load += new System.EventHandler(this.asiento_contable_list_Load);

            this.panelButtons.ResumeLayout(false);
            this.panelBtnEliminar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransacciones)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.DataGridView dgvTransacciones;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnVerReporte;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Panel panelBtnEliminar;
    }
}

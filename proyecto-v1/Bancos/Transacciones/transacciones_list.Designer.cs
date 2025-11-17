namespace proyecto_v1
{
    partial class transacciones_list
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
            this.btnCrearIngresos = new System.Windows.Forms.Button();
            this.btnCrearEgresos = new System.Windows.Forms.Button();

            this.panelButtons.SuspendLayout();
            this.SuspendLayout();

            // panelButtons
            this.panelButtons.BackColor = System.Drawing.Color.Gainsboro;
            this.panelButtons.Controls.Add(this.btnCrearEgresos);
            this.panelButtons.Controls.Add(this.btnCrearIngresos);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelButtons.Location = new System.Drawing.Point(0, 0);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(800, 64);
            this.panelButtons.TabIndex = 0;

            // btnCrearIngresos
            this.btnCrearIngresos.BackgroundImage = null;
            this.btnCrearIngresos.Location = new System.Drawing.Point(15, 15);
            this.btnCrearIngresos.Name = "btnCrearIngresos";
            this.btnCrearIngresos.Size = new System.Drawing.Size(180, 36);
            this.btnCrearIngresos.TabIndex = 0;
            this.btnCrearIngresos.Text = "CREAR INGRESOS";
            this.btnCrearIngresos.UseVisualStyleBackColor = true;
            this.btnCrearIngresos.Click += new System.EventHandler(this.btnCrearIngresos_Click);

            // btnCrearEgresos
            this.btnCrearEgresos.BackgroundImage = null;
            this.btnCrearEgresos.Location = new System.Drawing.Point(210, 15);
            this.btnCrearEgresos.Name = "btnCrearEgresos";
            this.btnCrearEgresos.Size = new System.Drawing.Size(180, 36);
            this.btnCrearEgresos.TabIndex = 1;
            this.btnCrearEgresos.Text = "CREAR EGRESOS";
            this.btnCrearEgresos.UseVisualStyleBackColor = true;
            this.btnCrearEgresos.Click += new System.EventHandler(this.btnCrearEgresos_Click);

            // transacciones_list
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.ClientSize = new System.Drawing.Size(800, 480);
            this.Controls.Add(this.panelButtons);
            this.MdiParent = null;
            this.Name = "transacciones_list";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Transacciones";

            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnCrearIngresos;
        private System.Windows.Forms.Button btnCrearEgresos;
    }
}

namespace proyecto_v1
{
    partial class productos_insert
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtCodigo = new TextBox();
            txtNombre = new TextBox();
            txtPrecio = new TextBox();
            txtStock = new TextBox();
            cmbCategoria = new ComboBox();
            dtpFecha = new DateTimePicker();
            pictureBox1 = new PictureBox();
            btnGuardar = new Button();
            button2 = new Button();
            button3 = new Button();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 88);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 0;
            label1.Text = "CODIGO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(11, 122);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 1;
            label2.Text = "NOMBRE";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(11, 155);
            label3.Name = "label3";
            label3.Size = new Size(47, 15);
            label3.TabIndex = 2;
            label3.Text = "PRECIO";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(11, 188);
            label4.Name = "label4";
            label4.Size = new Size(42, 15);
            label4.TabIndex = 3;
            label4.Text = "STOCK";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(11, 220);
            label5.Name = "label5";
            label5.Size = new Size(44, 15);
            label5.TabIndex = 4;
            label5.Text = "FECHA";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(11, 253);
            label6.Name = "label6";
            label6.Size = new Size(69, 15);
            label6.TabIndex = 5;
            label6.Text = "CATEGORIA";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(69, 80);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(100, 23);
            txtCodigo.TabIndex = 7;
            txtCodigo.KeyPress += txtCodigo_KeyPress;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(73, 114);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(227, 23);
            txtNombre.TabIndex = 8;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(64, 147);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(100, 23);
            txtPrecio.TabIndex = 9;
            txtPrecio.KeyPress += txtPrecio_KeyPress;
            // 
            // txtStock
            // 
            txtStock.Location = new Point(59, 180);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(105, 23);
            txtStock.TabIndex = 10;
            txtStock.KeyPress += txtStock_KeyPress;
            // 
            // cmbCategoria
            // 
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(86, 245);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(121, 23);
            cmbCategoria.TabIndex = 14;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(59, 212);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(230, 23);
            dtpFecha.TabIndex = 15;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.guardar_producto;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(318, 82);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(202, 186);
            pictureBox1.TabIndex = 16;
            pictureBox1.TabStop = false;
            // 
            // btnGuardar
            // 
            btnGuardar.BackgroundImage = Properties.Resources.guardar1;
            btnGuardar.BackgroundImageLayout = ImageLayout.Stretch;
            btnGuardar.Location = new Point(64, 285);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(100, 74);
            btnGuardar.TabIndex = 17;
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // button2
            // 
            button2.BackgroundImage = Properties.Resources._4882674;
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.Location = new Point(259, 285);
            button2.Name = "button2";
            button2.Size = new Size(75, 74);
            button2.TabIndex = 18;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackgroundImage = Properties.Resources.salir;
            button3.BackgroundImageLayout = ImageLayout.Stretch;
            button3.Location = new Point(432, 285);
            button3.Name = "button3";
            button3.Size = new Size(88, 74);
            button3.TabIndex = 19;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(86, 9);
            label7.Name = "label7";
            label7.Size = new Size(370, 45);
            label7.TabIndex = 20;
            label7.Text = "REGISTRAR PRODUCTOS";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(443, 366);
            label8.Name = "label8";
            label8.Size = new Size(67, 15);
            label8.TabIndex = 21;
            label8.Text = "CANCELAR";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(269, 366);
            label9.Name = "label9";
            label9.Size = new Size(52, 15);
            label9.TabIndex = 22;
            label9.Text = "LIMPIAR";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(73, 366);
            label10.Name = "label10";
            label10.Size = new Size(61, 15);
            label10.TabIndex = 23;
            label10.Text = "GUARDAR";
            // 
            // productos_insert
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(564, 408);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(btnGuardar);
            Controls.Add(pictureBox1);
            Controls.Add(dtpFecha);
            Controls.Add(cmbCategoria);
            Controls.Add(txtStock);
            Controls.Add(txtPrecio);
            Controls.Add(txtNombre);
            Controls.Add(txtCodigo);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "productos_insert";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "productos_insert";
            Load += productos_insert_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtCodigo;
        private TextBox txtNombre;
        private TextBox txtPrecio;
        private TextBox txtStock;
        private ComboBox cmbCategoria;
        private DateTimePicker dtpFecha;
        private PictureBox pictureBox1;
        private Button btnGuardar;
        private Button button2;
        private Button button3;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
    }
}
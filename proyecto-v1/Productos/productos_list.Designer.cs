namespace proyecto_v1
{
    partial class productos_list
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
            dataGridView2 = new DataGridView();
            groupBox1 = new GroupBox();
            button5 = new Button();
            button4 = new Button();
            cmbTipoMovimiento = new ComboBox();
            label4 = new Label();
            dateTimePicker = new DateTimePicker();
            label3 = new Label();
            label2 = new Label();
            cmbCategoria = new ComboBox();
            label1 = new Label();
            txtNombre = new TextBox();
            groupBox2 = new GroupBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(12, 126);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.Size = new Size(844, 296);
            dataGridView2.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button5);
            groupBox1.Controls.Add(button4);
            groupBox1.Controls.Add(cmbTipoMovimiento);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(dateTimePicker);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(cmbCategoria);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtNombre);
            groupBox1.Location = new Point(12, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(452, 117);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "BUSCAR";
            // 
            // button5
            // 
            button5.Location = new Point(360, 38);
            button5.Name = "button5";
            button5.Size = new Size(75, 72);
            button5.TabIndex = 0;
            button5.Text = "GENERAR REPORTE PDF";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click_1;
            // 
            // button4
            // 
            button4.Location = new Point(271, 39);
            button4.Name = "button4";
            button4.Size = new Size(75, 72);
            button4.TabIndex = 0;
            button4.Text = "MOSTRAR TODO";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // cmbTipoMovimiento
            // 
            cmbTipoMovimiento.FormattingEnabled = true;
            cmbTipoMovimiento.Location = new Point(144, 88);
            cmbTipoMovimiento.Name = "cmbTipoMovimiento";
            cmbTipoMovimiento.Size = new Size(121, 23);
            cmbTipoMovimiento.TabIndex = 7;
            cmbTipoMovimiento.SelectedIndexChanged += cmbTipoMovimiento_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(144, 70);
            label4.Name = "label4";
            label4.Size = new Size(108, 15);
            label4.TabIndex = 6;
            label4.Text = "TIPO MOVIMIENTO";
            // 
            // dateTimePicker
            // 
            dateTimePicker.Location = new Point(144, 39);
            dateTimePicker.Name = "dateTimePicker";
            dateTimePicker.Size = new Size(121, 23);
            dateTimePicker.TabIndex = 5;
            dateTimePicker.Value = new DateTime(2025, 11, 12, 0, 0, 0, 0);
            dateTimePicker.ValueChanged += dateTimePicker_ValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(144, 21);
            label3.Name = "label3";
            label3.Size = new Size(44, 15);
            label3.TabIndex = 4;
            label3.Text = "FECHA";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 70);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 3;
            label2.Text = "CATEGORIA";
            // 
            // cmbCategoria
            // 
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(6, 88);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(128, 23);
            cmbCategoria.TabIndex = 2;
            cmbCategoria.SelectedIndexChanged += cmbCategoria_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 21);
            label1.Name = "label1";
            label1.Size = new Size(56, 15);
            label1.TabIndex = 1;
            label1.Text = "NOMBRE";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(6, 39);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(128, 23);
            txtNombre.TabIndex = 0;
            txtNombre.TextChanged += textBox1_TextChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(button3);
            groupBox2.Controls.Add(button2);
            groupBox2.Controls.Add(button1);
            groupBox2.Location = new Point(483, 3);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(373, 117);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "CONTROL";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(231, 97);
            label7.Name = "label7";
            label7.Size = new Size(60, 15);
            label7.TabIndex = 5;
            label7.Text = "ELIMINAR";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(131, 97);
            label6.Name = "label6";
            label6.Size = new Size(44, 15);
            label6.TabIndex = 4;
            label6.Text = "EDITAR";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(28, 97);
            label5.Name = "label5";
            label5.Size = new Size(57, 15);
            label5.TabIndex = 3;
            label5.Text = "INSERTAR";
            // 
            // button3
            // 
            button3.BackgroundImage = Properties.Resources.borrar;
            button3.BackgroundImageLayout = ImageLayout.Stretch;
            button3.Location = new Point(218, 22);
            button3.Name = "button3";
            button3.Size = new Size(83, 72);
            button3.TabIndex = 2;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackgroundImage = Properties.Resources._3938680;
            button2.BackgroundImageLayout = ImageLayout.Stretch;
            button2.Location = new Point(117, 22);
            button2.Name = "button2";
            button2.Size = new Size(83, 72);
            button2.TabIndex = 1;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackgroundImage = Properties.Resources.guardar_producto;
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.Location = new Point(16, 21);
            button1.Name = "button1";
            button1.Size = new Size(83, 72);
            button1.TabIndex = 0;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // productos_list
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(868, 432);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(dataGridView2);
            Name = "productos_list";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PRODUCTOS";
            Load += productos_list_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView2;
        private GroupBox groupBox1;
        private DateTimePicker dateTimePicker;
        private Label label3;
        private Label label2;
        private ComboBox cmbCategoria;
        private Label label1;
        private TextBox txtNombre;
        private GroupBox groupBox2;
        private ComboBox cmbTipoMovimiento;
        private Label label4;
        private Button button1;
        private Button button3;
        private Button button2;
        private Button button4;
        private Button button5;
        private Label label7;
        private Label label6;
        private Label label5;
    }
}
namespace proyecto_v1
{
    partial class users_insertar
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
            btnGuardar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txt_dedula = new TextBox();
            txt_nombres = new TextBox();
            txt_telefono = new TextBox();
            txt_usuario = new TextBox();
            txt_password = new TextBox();
            btnCancelar = new Button();
            button3 = new Button();
            pictureBox1 = new PictureBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.BackgroundImage = Properties.Resources.guardar1;
            btnGuardar.BackgroundImageLayout = ImageLayout.Stretch;
            btnGuardar.Location = new Point(26, 255);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(83, 70);
            btnGuardar.TabIndex = 0;
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 37);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 1;
            label1.Text = "CEDULA";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 80);
            label2.Name = "label2";
            label2.Size = new Size(62, 15);
            label2.TabIndex = 2;
            label2.Text = "NOMBRES";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 123);
            label3.Name = "label3";
            label3.Size = new Size(64, 15);
            label3.TabIndex = 3;
            label3.Text = "TELEFONO";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(26, 165);
            label4.Name = "label4";
            label4.Size = new Size(56, 15);
            label4.TabIndex = 4;
            label4.Text = "USUARIO";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(26, 217);
            label5.Name = "label5";
            label5.Size = new Size(83, 15);
            label5.TabIndex = 5;
            label5.Text = "CONTRASEÑA";
            // 
            // txt_dedula
            // 
            txt_dedula.Location = new Point(104, 34);
            txt_dedula.Name = "txt_dedula";
            txt_dedula.Size = new Size(175, 23);
            txt_dedula.TabIndex = 6;
            txt_dedula.KeyPress += txt_dedula_KeyPress;
            // 
            // txt_nombres
            // 
            txt_nombres.Location = new Point(104, 77);
            txt_nombres.Name = "txt_nombres";
            txt_nombres.Size = new Size(175, 23);
            txt_nombres.TabIndex = 7;
            // 
            // txt_telefono
            // 
            txt_telefono.Location = new Point(104, 115);
            txt_telefono.Name = "txt_telefono";
            txt_telefono.Size = new Size(175, 23);
            txt_telefono.TabIndex = 8;
            txt_telefono.KeyPress += txt_telefono_KeyPress;
            // 
            // txt_usuario
            // 
            txt_usuario.Location = new Point(104, 162);
            txt_usuario.Name = "txt_usuario";
            txt_usuario.Size = new Size(175, 23);
            txt_usuario.TabIndex = 9;
            // 
            // txt_password
            // 
            txt_password.Location = new Point(115, 209);
            txt_password.Name = "txt_password";
            txt_password.Size = new Size(164, 23);
            txt_password.TabIndex = 10;
            // 
            // btnCancelar
            // 
            btnCancelar.BackgroundImage = Properties.Resources.x;
            btnCancelar.BackgroundImageLayout = ImageLayout.Stretch;
            btnCancelar.Location = new Point(388, 255);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(83, 70);
            btnCancelar.TabIndex = 11;
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.BackgroundImage = Properties.Resources._4882674;
            button3.BackgroundImageLayout = ImageLayout.Stretch;
            button3.Location = new Point(204, 255);
            button3.Name = "button3";
            button3.Size = new Size(75, 70);
            button3.TabIndex = 12;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.user;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(295, 34);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(176, 198);
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(38, 337);
            label6.Name = "label6";
            label6.Size = new Size(61, 15);
            label6.TabIndex = 14;
            label6.Text = "GUARDAR";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(214, 337);
            label7.Name = "label7";
            label7.Size = new Size(52, 15);
            label7.TabIndex = 15;
            label7.Text = "LIMPIAR";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(404, 337);
            label8.Name = "label8";
            label8.Size = new Size(67, 15);
            label8.TabIndex = 16;
            label8.Text = "CANCELAR";
            // 
            // users_insertar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(504, 373);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(pictureBox1);
            Controls.Add(button3);
            Controls.Add(btnCancelar);
            Controls.Add(txt_password);
            Controls.Add(txt_usuario);
            Controls.Add(txt_telefono);
            Controls.Add(txt_nombres);
            Controls.Add(txt_dedula);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnGuardar);
            FormBorderStyle = FormBorderStyle.None;
            Name = "users_insertar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "users_insertar";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGuardar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txt_dedula;
        private TextBox txt_nombres;
        private TextBox txt_telefono;
        private TextBox txt_usuario;
        private TextBox txt_password;
        private Button btnCancelar;
        private Button button3;
        private PictureBox pictureBox1;
        private Label label6;
        private Label label7;
        private Label label8;
    }
}
namespace proyecto_v1
{
    partial class login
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
            btn_ingresar = new Button();
            btn_cancelar = new Button();
            label1 = new Label();
            label2 = new Label();
            txt_usuario = new TextBox();
            txt_password = new TextBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btn_ingresar
            // 
            btn_ingresar.Location = new Point(136, 309);
            btn_ingresar.Name = "btn_ingresar";
            btn_ingresar.Size = new Size(98, 23);
            btn_ingresar.TabIndex = 0;
            btn_ingresar.Text = "INGRESAR";
            btn_ingresar.UseVisualStyleBackColor = true;
            btn_ingresar.Click += btn_ingresar_Click;
            // 
            // btn_cancelar
            // 
            btn_cancelar.Location = new Point(14, 309);
            btn_cancelar.Name = "btn_cancelar";
            btn_cancelar.Size = new Size(93, 23);
            btn_cancelar.TabIndex = 1;
            btn_cancelar.Text = "CANCELAR";
            btn_cancelar.UseVisualStyleBackColor = true;
            btn_cancelar.Click += btn_cancelar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(14, 203);
            label1.Name = "label1";
            label1.Size = new Size(56, 15);
            label1.TabIndex = 2;
            label1.Text = "USUARIO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 247);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 3;
            label2.Text = "CONTRASEÑA";
            // 
            // txt_usuario
            // 
            txt_usuario.Location = new Point(122, 195);
            txt_usuario.Name = "txt_usuario";
            txt_usuario.Size = new Size(112, 23);
            txt_usuario.TabIndex = 4;
            txt_usuario.Text = "admin";
            // 
            // txt_password
            // 
            txt_password.Location = new Point(122, 239);
            txt_password.Name = "txt_password";
            txt_password.PasswordChar = '*';
            txt_password.Size = new Size(112, 23);
            txt_password.TabIndex = 5;
            txt_password.Text = "admin";
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.usuarios_001;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(47, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(171, 166);
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(264, 372);
            Controls.Add(pictureBox1);
            Controls.Add(txt_password);
            Controls.Add(txt_usuario);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btn_cancelar);
            Controls.Add(btn_ingresar);
            Name = "login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "INICIO";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_ingresar;
        private Button btn_cancelar;
        private Label label1;
        private Label label2;
        private TextBox txt_usuario;
        private TextBox txt_password;
        private PictureBox pictureBox1;
    }
}
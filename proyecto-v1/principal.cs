using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto_v1
{
    public partial class principal : Form
    {
        public principal()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            label1.Text = SesionUsuario.UsuarioActual.NOMBRE_USER;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            usuarios frmUsuarios = new usuarios();
            frmUsuarios.MdiParent = this; // 'this' es el formulario 'principal'
            frmUsuarios.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            productos_list frmProductosListar = new productos_list();
            frmProductosListar.MdiParent = this; // 'this' es el formulario 'principal'
            frmProductosListar.Show();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            login lg = new login();
            lg.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            users_insertar frmInsertar = new users_insertar();
            frmInsertar.MdiParent = this; // 'this' es el formulario 'principal'
            frmInsertar.Show();
        }

        private void principal_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            usuarios frmUsuarios = new usuarios();
            frmUsuarios.MdiParent = this; // 'this' es el formulario 'principal'
            frmUsuarios.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            productos_insert frmProductosInsert = new productos_insert();
            frmProductosInsert.MdiParent = this; // 'this' es el formulario 'principal'
            frmProductosInsert.Show();
        }

        private void btnBancosCuentas_Click(object sender, EventArgs e)
        {
            cuentas_list frm = new cuentas_list();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }

        private void btnBancosTransacciones_Click(object sender, EventArgs e)
        {
            transacciones_list frm = new transacciones_list();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }

        private void btnBancosAsiento_Click(object sender, EventArgs e)
        {
            asiento_contable_list frm = new asiento_contable_list();
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }
    }
}

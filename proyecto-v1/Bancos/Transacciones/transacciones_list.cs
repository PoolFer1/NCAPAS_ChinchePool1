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
    public partial class transacciones_list : Form
    {
        public transacciones_list()
        {
            InitializeComponent();
        }

        private void btnCrearIngresos_Click(object sender, EventArgs e)
        {
            transacciones_insert frm = new transacciones_insert("INGRESO");
            frm.ShowDialog();
        }

        private void btnCrearEgresos_Click(object sender, EventArgs e)
        {
            transacciones_insert frm = new transacciones_insert("EGRESO");
            frm.ShowDialog();
        }
    }
}

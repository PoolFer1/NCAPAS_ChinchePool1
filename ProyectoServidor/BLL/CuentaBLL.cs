using System;
using System.Collections.Generic;
using ProyectoServidor.DAL;
using ProyectoServidor.Modelos;

namespace ProyectoServidor.BLL
{
    public class CuentaBLL
    {
        private CuentaDAL dal = new CuentaDAL();

        public List<CuentaBancaria> ObtenerCuentas()
        {
            return dal.ObtenerCuentas();
        }

        public bool InsertarCuenta(InsertCuentaRequest req)
        {
            var c = new CuentaBancaria{
                NumeroCuenta = req.NumeroCuenta,
                Cliente = req.Cliente,
                Descripcion = req.Descripcion,
                Moneda = req.Moneda,
                Saldo = 0m
            };
            return dal.InsertarCuenta(c);
        }

        public bool EliminarCuenta(int id)
        {
            return dal.DeleteCuenta(id);
        }

        public bool ActualizarCuenta(CuentaBancaria update)
        {
            return dal.UpdateCuenta(update);
        }
    }
}

using System;
using System.Collections.Generic;
using ProyectoServidor.DAL;
using ProyectoServidor.Modelos;

namespace ProyectoServidor.BLL
{
    public class TransaccionBLL
    {
        private TransaccionDAL dal = new TransaccionDAL();

        public List<TransaccionCab> ObtenerTransacciones()
        {
            return dal.ObtenerTransacciones();
        }

        public List<TipoTransaccion> ObtenerTipos()
        {
            return dal.ObtenerTipos();
        }

        public List<dynamic> ObtenerTransaccionesConSigno()
        {
            return dal.ObtenerTransaccionesConSigno();
        }

        public bool InsertarTransaccion(InsertTransaccionRequest req)
        {
            var cab = new TransaccionCab{
                Codigo = req.Codigo,
                CuentaId = req.CuentaId,
                Descripcion = req.Descripcion,
                Fecha = DateTime.Now,
                Total = 0m
            };
            decimal total = 0m;
            var detalles = req.Detalles ?? new List<TransaccionDet>();
            foreach(var d in detalles) total += d.Valor;
            cab.Total = total;
            return dal.InsertarTransaccionConDetalles(cab, detalles);
        }

        public bool InsertarIngreso(decimal valor, int tipoId, string descripcion, DateTime fecha, int idCuenta)
        {
            var det = new TransaccionDet
            {
                Fecha = fecha,
                TipoId = tipoId,
                Valor = valor,
                Descripcion = descripcion
            };
            bool ok = dal.InsertarTransaccionDetalle(det);
            if (ok && idCuenta > 0)
            {
                // Actualizar saldo de la cuenta (ingreso = sumar)
                var cuentaDal = new CuentaDAL();
                cuentaDal.ActualizarSaldoCuenta(idCuenta, valor);
            }
            return ok;
        }

        public bool InsertarEgreso(decimal valor, int tipoId, string descripcion, DateTime fecha, int idCuenta)
        {
            var det = new TransaccionDet
            {
                Fecha = fecha,
                TipoId = tipoId,
                Valor = -valor,  // Negativo para egresos
                Descripcion = descripcion
            };
            bool ok = dal.InsertarTransaccionDetalle(det);
            if (ok && idCuenta > 0)
            {
                // Actualizar saldo de la cuenta (egreso = restar)
                var cuentaDal = new CuentaDAL();
                cuentaDal.ActualizarSaldoCuenta(idCuenta, -valor);
            }
            return ok;
        }

        public bool EliminarTransaccion(int idDet)
        {
            return dal.DeleteTransaccion(idDet);
        }
    }
}

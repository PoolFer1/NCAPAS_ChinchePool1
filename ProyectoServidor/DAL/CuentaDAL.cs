using System;
using System.Collections.Generic;
using System.Linq;
using ProyectoServidor.Modelos;

namespace ProyectoServidor.DAL
{
    // Implementación en memoria (temporal) para que el servidor sea funcional.
    // Más adelante puede reemplazarse por acceso real a Oracle usando las
    // cadenas SQL y la configuración existentes en App.config.
    public class CuentaDAL
    {
        private static readonly object _lock = new object();
        private static List<CuentaBancaria> _cuentas;
        private static int _nextId = 1;

        static CuentaDAL()
        {
            // Inicializar datos de ejemplo una sola vez
            _cuentas = new List<CuentaBancaria>(){
                new CuentaBancaria{ IdCuenta = _nextId++, NumeroCuenta = "001-123456", Cliente = "Cliente A", Descripcion = "Cuenta corriente", Moneda = "USD", Saldo = 1500.50m },
                new CuentaBancaria{ IdCuenta = _nextId++, NumeroCuenta = "002-654321", Cliente = "Cliente B", Descripcion = "Cuenta ahorro", Moneda = "USD", Saldo = 3200.00m }
            };
        }

        public List<CuentaBancaria> ObtenerCuentas()
        {
            lock (_lock)
            {
                // Devolver copia para evitar manipulación externa
                return _cuentas.Select(c => new CuentaBancaria
                {
                    IdCuenta = c.IdCuenta,
                    NumeroCuenta = c.NumeroCuenta,
                    Cliente = c.Cliente,
                    Descripcion = c.Descripcion,
                    Moneda = c.Moneda,
                    Saldo = c.Saldo
                }).ToList();
            }
        }

        public bool InsertarCuenta(CuentaBancaria c)
        {
            if (c == null) return false;
            lock (_lock)
            {
                c.IdCuenta = _nextId++;
                // Asegurarse de que no haya número duplicado (simple check)
                if (_cuentas.Any(x => x.NumeroCuenta == c.NumeroCuenta)) return false;
                // Asignar moneda por defecto a USD si no se proporciona
                if (string.IsNullOrEmpty(c.Moneda)) c.Moneda = "USD";
                _cuentas.Add(new CuentaBancaria
                {
                    IdCuenta = c.IdCuenta,
                    NumeroCuenta = c.NumeroCuenta,
                    Cliente = c.Cliente,
                    Descripcion = c.Descripcion,
                    Moneda = c.Moneda,
                    Saldo = c.Saldo
                });
                return true;
            }
        }

        public bool DeleteCuenta(int id)
        {
            lock (_lock)
            {
                var item = _cuentas.FirstOrDefault(x => x.IdCuenta == id);
                if (item == null) return false;
                _cuentas.Remove(item);
                return true;
            }
        }

        public bool UpdateCuenta(CuentaBancaria c)
        {
            if (c == null) return false;
            lock (_lock)
            {
                var item = _cuentas.FirstOrDefault(x => x.IdCuenta == c.IdCuenta);
                if (item == null) return false;
                // Prevent duplicate account number on other records
                if (_cuentas.Any(x => x.IdCuenta != c.IdCuenta && x.NumeroCuenta == c.NumeroCuenta)) return false;
                // Asignar moneda por defecto a USD si no se proporciona
                if (string.IsNullOrEmpty(c.Moneda)) c.Moneda = "USD";
                item.NumeroCuenta = c.NumeroCuenta;
                item.Cliente = c.Cliente;
                item.Descripcion = c.Descripcion;
                item.Moneda = c.Moneda;
                item.Saldo = c.Saldo;
                return true;
            }
        }

        public bool ActualizarSaldoCuenta(int idCuenta, decimal montoAjuste)
        {
            lock (_lock)
            {
                var item = _cuentas.FirstOrDefault(x => x.IdCuenta == idCuenta);
                if (item == null) return false;
                item.Saldo += montoAjuste;
                return true;
            }
        }

        public CuentaBancaria ObtenerCuentaPorId(int idCuenta)
        {
            lock (_lock)
            {
                var item = _cuentas.FirstOrDefault(x => x.IdCuenta == idCuenta);
                if (item == null) return null;
                return new CuentaBancaria
                {
                    IdCuenta = item.IdCuenta,
                    NumeroCuenta = item.NumeroCuenta,
                    Cliente = item.Cliente,
                    Descripcion = item.Descripcion,
                    Moneda = item.Moneda,
                    Saldo = item.Saldo
                };
            }
        }
    }
}

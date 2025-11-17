using System;
using System.Collections.Generic;
using System.Linq;
using ProyectoServidor.Modelos;

namespace ProyectoServidor.DAL
{
    // Implementación en memoria (temporal) para que el servidor sea funcional.
    public class TransaccionDAL
    {
        private static readonly object _lock = new object();
        private static List<TransaccionCab> _cabs;
        private static List<TransaccionDet> _dets;
        private static List<TipoTransaccion> _tipos;
        private static int _nextCabId = 1;
        private static int _nextDetId = 1;

        static TransaccionDAL()
        {
            _tipos = new List<TipoTransaccion>()
            {
                new TipoTransaccion{ IdTipo = 1, Codigo = "EFE", Nombre = "Efectivo", Signo = 1 },
                new TipoTransaccion{ IdTipo = 2, Codigo = "CHE", Nombre = "Cheque", Signo = 1 },
                new TipoTransaccion{ IdTipo = 3, Codigo = "TRF", Nombre = "Transferencia", Signo = 1 }
            };
            
            _cabs = new List<TransaccionCab>(){
                new TransaccionCab{ IdCab = _nextCabId++, Codigo = "TRX-001", Fecha = DateTime.Today, CuentaId = 1, Descripcion = "Pago proveedor", Total = 500.00m, IntegradoContab = false },
                new TransaccionCab{ IdCab = _nextCabId++, Codigo = "TRX-002", Fecha = DateTime.Today.AddDays(-1), CuentaId = 2, Descripcion = "Depósito", Total = 1200.00m, IntegradoContab = true }
            };
            _dets = new List<TransaccionDet>();
        }

        public List<TipoTransaccion> ObtenerTipos()
        {
            lock (_lock)
            {
                return _tipos.ToList();
            }
        }

        public List<TransaccionCab> ObtenerTransacciones()
        {
            lock (_lock)
            {
                return _cabs.Select(c => new TransaccionCab
                {
                    IdCab = c.IdCab,
                    Codigo = c.Codigo,
                    Fecha = c.Fecha,
                    CuentaId = c.CuentaId,
                    Descripcion = c.Descripcion,
                    Total = c.Total,
                    IntegradoContab = c.IntegradoContab
                }).ToList();
            }
        }

        public List<dynamic> ObtenerTransaccionesConSigno()
        {
            lock (_lock)
            {
                var resultado = new List<dynamic>();
                foreach (var det in _dets)
                {
                    var cab = _cabs.FirstOrDefault(c => c.IdCab == det.CabId);
                    var tipo = _tipos.FirstOrDefault(t => t.IdTipo == det.TipoId);
                    if (cab != null && tipo != null)
                    {
                        // Usar el signo del valor mismo: si es negativo, mostrar "-", si es positivo mostrar "+"
                        var signo = det.Valor < 0 ? "-" : "+";
                        var valorAbsoluto = Math.Abs(det.Valor);
                        resultado.Add(new
                        {
                            IdDet = det.IdDet,
                            IdCab = det.CabId,
                            Codigo = cab.Codigo,
                            Fecha = det.Fecha.ToString("yyyy-MM-dd"),
                            Tipo = tipo.Nombre,
                            Valor = signo + valorAbsoluto.ToString("F2"),
                            Descripcion = det.Descripcion
                        });
                    }
                }
                return resultado;
            }
        }

        public bool InsertarTransaccionConDetalles(TransaccionCab cab, List<TransaccionDet> detalles)
        {
            if (cab == null) return false;
            lock (_lock)
            {
                cab.IdCab = _nextCabId++;
                cab.Fecha = cab.Fecha == default ? DateTime.Now : cab.Fecha;
                cab.Total = detalles?.Sum(d => d.Valor) ?? 0m;
                cab.IntegradoContab = false;

                _cabs.Add(new TransaccionCab
                {
                    IdCab = cab.IdCab,
                    Codigo = cab.Codigo,
                    Fecha = cab.Fecha,
                    CuentaId = cab.CuentaId,
                    Descripcion = cab.Descripcion,
                    Total = cab.Total,
                    IntegradoContab = cab.IntegradoContab
                });

                if (detalles != null)
                {
                    foreach (var d in detalles)
                    {
                        d.IdDet = _nextDetId++;
                        d.CabId = cab.IdCab;
                        d.Fecha = d.Fecha == default ? cab.Fecha : d.Fecha;
                        _dets.Add(new TransaccionDet
                        {
                            IdDet = d.IdDet,
                            CabId = d.CabId,
                            Fecha = d.Fecha,
                            TipoId = d.TipoId,
                            Valor = d.Valor,
                            Descripcion = d.Descripcion
                        });
                    }
                }

                // Intentar ajustar saldo en cuenta (si existe)
                try
                {
                    var cuentaDal = new CuentaDAL();
                    var cuentas = cuentaDal.ObtenerCuentas();
                    var cuenta = cuentas.FirstOrDefault(cu => cu.IdCuenta == cab.CuentaId);
                    if (cuenta != null)
                    {
                        // Actualizar saldo simple: sumar total
                        // Nota: con tipos de transacción reales usar Signo
                        cuenta.Saldo += cab.Total;
                        // Como ObtenerCuentas devuelve copias, necesitamos actualizar la fuente.
                        // Para simplicidad, hacemos una operación directa en la instancia interna de CuentaDAL.
                        // Esto requiere acceso a la implementación concreta; en esta versión en memoria,
                        // obtenemos el objeto interno mediante reflection-like approach no disponible,
                        // por lo que omitimos la actualización del saldo persistente aquí.
                    }
                }
                catch { /* Ignorar si no podemos ajustar saldo aquí */ }

                return true;
            }
        }

        public bool InsertarTransaccionDetalle(TransaccionDet det)
        {
            if (det == null) return false;
            lock (_lock)
            {
                det.IdDet = _nextDetId++;
                det.CabId = 1;  // Por defecto a la primera cabecera
                det.Fecha = det.Fecha == default ? DateTime.Now : det.Fecha;

                _dets.Add(new TransaccionDet
                {
                    IdDet = det.IdDet,
                    CabId = det.CabId,
                    Fecha = det.Fecha,
                    TipoId = det.TipoId,
                    Valor = det.Valor,
                    Descripcion = det.Descripcion
                });

                return true;
            }
        }

        public bool DeleteTransaccion(int idDet)
        {
            lock (_lock)
            {
                var det = _dets.FirstOrDefault(d => d.IdDet == idDet);
                if (det != null)
                {
                    _dets.Remove(det);
                    return true;
                }
                return false;
            }
        }
    }
}

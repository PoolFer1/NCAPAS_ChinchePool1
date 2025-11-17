using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto_v1.Modelos
{
    //Clase para representar al usuario (para la lista)
    public class Usuario
    {
        public int ID_USER { get; set; }
        public string CI_USER { get; set; }
        public string NOMBRE_USER { get; set; }
        public string TELEFONO_USER { get; set; }
        public string USUARIO_USER { get; set; }
    }

    //Clase "Envoltorio" para peticiones del Cliente al Servidor
    public class ClientRequest
    {
        public string Comando { get; set; }
        public string Payload { get; set; }
    }

    //Clase "Envoltorio" para respuestas del Servidor al Cliente
    public class ServerResponse
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; }
        public string Payload { get; set; }
    }

    //Clase específica para el payload de Login
    public class LoginRequest
    {
        public string Usuario { get; set; }
        public string Password { get; set; }
    }

    public class InsertUsuarioRequest
    {
        public string CiUser { get; set; }
        public string NombreUser { get; set; }
        public string TelefonoUser { get; set; }
        public string UsuarioUser { get; set; }
        public string PasswordUser { get; set; }
    }
    public class UpdateUsuarioRequest
    {
        public int IdUser { get; set; } // ¡La clave para saber a quién editar!
        public string CiUser { get; set; }
        public string NombreUser { get; set; }
        public string TelefonoUser { get; set; }
        public string UsuarioUser { get; set; }
        public string PasswordUser { get; set; } // Dejar vacío para no cambiar
    }

    public class Producto
    {
        public int IdProd { get; set; }
        public int CodigoProd { get; set; }
        public string NombreProd { get; set; }

        // CORRECCIÓN CLAVE: Usamos 'decimal' en lugar de 'int'
        // Esto permite guardar centavos (ej: 1500.50) y coincide con Oracle NUMBER(10,2)
        public decimal PrecioProd { get; set; }

        // También 'decimal' para el stock si manejas cantidades fraccionadas (ej: 1.5 kg)
        public decimal StockProd { get; set; }

        public DateTime FechaProd { get; set; }
        public string CategoriaProd { get; set; }
        public string MovimientoProd { get; set; }
    }

    public class DeleteProductoRequest
    {
        public int IdProd { get; set; }
    }

    public class UpdateProductoRequest
    {
        public int IdProd { get; set; } // ¡Fundamental para el UPDATE!
        public int CodigoProd { get; set; }
        public string NombreProd { get; set; }
        public decimal PrecioProd { get; set; }
        public decimal StockProd { get; set; }
        public string CategoriaProd { get; set; }

        public DateTime FechaProd { get; set; }
        // Nota: Fecha y Movimiento generalmente no se cambian al editar datos básicos,
        // pero depende de tu regla de negocio. Por ahora editaremos lo básico.
    }
    public class CuentaBancaria
{
    public int IdCuenta { get; set; }
    public string NumeroCuenta { get; set; }
    public string Cliente { get; set; }
    public string Descripcion { get; set; }
    public string Moneda { get; set; }
    public decimal Saldo { get; set; }
}

public class TipoTransaccion
{
    public int IdTipo { get; set; }
    public string Codigo { get; set; }
    public string Nombre { get; set; }
    public int Signo { get; set; } // 1 ó -1
}

public class TransaccionCab
{
    public int IdCab { get; set; }
    public string Codigo { get; set; }
    public DateTime Fecha { get; set; }
    public int CuentaId { get; set; }
    public string Descripcion { get; set; }
    public decimal Total { get; set; }
    public bool IntegradoContab { get; set; }
}

public class TransaccionDet
{
    public int IdDet { get; set; }
    public int CabId { get; set; }
    public DateTime Fecha { get; set; }
    public int TipoId { get; set; }
    public decimal Valor { get; set; }
    public string Descripcion { get; set; }
}

// Requests para servidor
public class InsertCuentaRequest
{
    public string NumeroCuenta { get; set; }
    public string Cliente { get; set; }
    public string Descripcion { get; set; }
    public string Moneda { get; set; }
}

public class InsertTransaccionRequest
{
    public string Codigo { get; set; }
    public int CuentaId { get; set; }
    public string Descripcion { get; set; }
    public List<TransaccionDet> Detalles { get; set; }
}
}

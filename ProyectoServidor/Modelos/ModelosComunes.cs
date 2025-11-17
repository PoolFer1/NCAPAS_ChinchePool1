using System;

// Asegúrate que este 'namespace' coincida con tu proyecto Servidor
namespace ProyectoServidor.Modelos
{
    // 1. Clase para representar al usuario (para la lista)
    // NOTA: No incluimos el PASSWORD por seguridad
    public class Usuario
    {
        public int ID_USER { get; set; }
        public string CI_USER { get; set; }
        public string NOMBRE_USER { get; set; }
        public string TELEFONO_USER { get; set; }
        public string USUARIO_USER { get; set; }
    }

    // 2. Clase "Envoltorio" para peticiones del Cliente al Servidor
    // Esto nos permite manejar múltiples comandos
    public class ClientRequest
    {
        // Ej: "LOGIN", "GET_USERS"
        public string Comando { get; set; }

        // Un string JSON que contiene los datos específicos (ej: el LoginRequest)
        public string Payload { get; set; }
    }

    // 3. Clase "Envoltorio" para respuestas del Servidor al Cliente
    public class ServerResponse
    {
        public bool Exito { get; set; }
        public string Mensaje { get; set; }

        // Un string JSON que contiene la respuesta (ej: la lista de usuarios)
        public string Payload { get; set; }
    }

    // 4. Clase específica para el payload de Login
    // Esta clase viaja "dentro" del Payload de un ClientRequest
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

    // Bancos: DTOs para cuentas y transacciones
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
        public int Signo { get; set; } // 1 o -1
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
        public System.Collections.Generic.List<TransaccionDet> Detalles { get; set; }
    }

    public class AsientoContable
    {
        public int IdAsiento { get; set; }
        public DateTime Fecha { get; set; }
        public string Referencia { get; set; }
        public string Origen { get; set; }
        public string JsonPayload { get; set; }
    }
}
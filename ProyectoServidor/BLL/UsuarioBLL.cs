using ProyectoServidor.Modelos;
using ProyectoServidor.DAL;
using System;
using System.Collections.Generic;
using Newtonsoft.Json; // <-- ¡ASEGÚRATE DE TENER ESTE USING!

namespace ProyectoServidor.BLL
{
    public class UsuarioBLL
    {
        private UsuarioDAL dal = new UsuarioDAL();

        /// <summary>
        /// Procesa la solicitud de Login
        /// </summary>
        public ServerResponse ProcesarLogin(LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.Usuario) || string.IsNullOrEmpty(request.Password))
            {
                return new ServerResponse { Exito = false, Mensaje = "El usuario y la contraseña no pueden estar vacíos." };
            }

            // Llamamos al nuevo método de la DAL
            Usuario usuarioValidado = dal.ObtenerUsuarioPorCredenciales(request.Usuario, request.Password);

            if (usuarioValidado != null) // ¡Login exitoso!
            {
                // Convertimos el objeto Usuario a un string JSON
                string payloadJson = JsonConvert.SerializeObject(usuarioValidado);

                return new ServerResponse
                {
                    Exito = true,
                    Mensaje = "¡Bienvenido!",
                    Payload = payloadJson // <-- ¡AQUÍ ESTÁ LA SOLUCIÓN!
                };
            }
            else // Login fallido
            {
                return new ServerResponse
                {
                    Exito = false,
                    Mensaje = "Usuario o contraseña incorrectos."
                    // Payload se queda null por defecto, lo cual está bien para un error
                };
            }
        }

        /// <summary>
        /// Procesa la solicitud de Listar Usuarios
        /// </summary>
        public List<Usuario> ListarUsuarios()
        {
            return dal.ListarUsuarios();
        }

        public ServerResponse ProcesarInsertarUsuario(InsertUsuarioRequest request)
        {
            // Regla 1: Validar campos vacíos
            if (string.IsNullOrEmpty(request.CiUser) ||
                string.IsNullOrEmpty(request.NombreUser) ||
                string.IsNullOrEmpty(request.UsuarioUser) ||
                string.IsNullOrEmpty(request.PasswordUser))
            {
                return new ServerResponse { Exito = false, Mensaje = "Cédula, Nombre, Usuario y Contraseña son obligatorios." };
            }

            // Regla 2: Validar duplicados
            if (dal.UsuarioYaExiste(request.UsuarioUser, request.CiUser))
            {
                return new ServerResponse { Exito = false, Mensaje = "La Cédula o el Nombre de Usuario ya están registrados." };
            }

            // --- ⚠️ ADVERTENCIA DE SEGURIDAD ---
            // NUNCA guardes contraseñas en texto plano.
            // Antes de pasar 'request' a la DAL, deberías hashear la contraseña.
            // Busca e instala el paquete NuGet "BCrypt.Net-Next" y haz:
            // request.PasswordUser = BCrypt.Net.BCrypt.HashPassword(request.PasswordUser);
            // ---------------------------------

            // Regla 3: Insertar en la DAL
            bool exitoInsercion = dal.InsertarUsuario(request);

            if (exitoInsercion)
            {
                return new ServerResponse { Exito = true, Mensaje = "Usuario registrado exitosamente." };
            }
            else
            {
                return new ServerResponse { Exito = false, Mensaje = "Error interno al guardar el usuario." };
            }
        }

        public ServerResponse ProcesarEliminarUsuario(int id)
        {
            // Regla 1: Validar ID
            if (id <= 0)
            {
                return new ServerResponse { Exito = false, Mensaje = "ID de usuario no válido." };
            }

            // Aquí podrías añadir más reglas, ej: "No eliminar al usuario 'admin' (ID=1)"

            // Regla 2: Llamar a la DAL
            bool exitoEliminacion = dal.EliminarUsuario(id);

            if (exitoEliminacion)
            {
                return new ServerResponse { Exito = true, Mensaje = "Usuario eliminado exitosamente." };
            }
            else
            {
                return new ServerResponse { Exito = false, Mensaje = "Error: El usuario no se pudo eliminar (o ya no existía)." };
            }
        }

        public ServerResponse ProcesarActualizarUsuario(UpdateUsuarioRequest request)
        {
            // Regla 1: Validar campos vacíos (la contraseña puede estar vacía)
            if (string.IsNullOrEmpty(request.CiUser) ||
                string.IsNullOrEmpty(request.NombreUser) ||
                string.IsNullOrEmpty(request.UsuarioUser))
            {
                return new ServerResponse { Exito = false, Mensaje = "Cédula, Nombre y Usuario son obligatorios." };
            }

            // Regla 2: Validar duplicados (excluyendo el ID actual)
            if (dal.UsuarioYaExisteParaActualizar(request.UsuarioUser, request.CiUser, request.IdUser))
            {
                return new ServerResponse { Exito = false, Mensaje = "La Cédula o el Nombre de Usuario ya están registrados por *otro* usuario." };
            }

            // Regla 3: Hashear contraseña SI se proporcionó una nueva
            if (!string.IsNullOrEmpty(request.PasswordUser))
            {
                // ¡Implementa Hashing aquí! (ej. BCrypt)
                // request.PasswordUser = BCrypt.Net.BCrypt.HashPassword(request.PasswordUser);
            }

            // Regla 4: Llamar a la DAL
            bool exitoActualizacion = dal.ActualizarUsuario(request);

            if (exitoActualizacion)
            {
                return new ServerResponse { Exito = true, Mensaje = "Usuario actualizado exitosamente." };
            }
            else
            {
                return new ServerResponse { Exito = false, Mensaje = "Error: El usuario no se pudo actualizar." };
            }
        }
    }
}
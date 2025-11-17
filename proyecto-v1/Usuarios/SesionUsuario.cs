using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using proyecto_v1.Modelos;

namespace proyecto_v1
{
    /// <summary>
    /// Esta clase estática (global) guarda la información del usuario
    /// que ha iniciado sesión.
    /// </summary>
    public static class SesionUsuario
    {
        // La "variable global" que guarda el objeto Usuario
        public static Usuario UsuarioActual { get; private set; }

        /// <summary>
        /// Llama a este método para "iniciar sesión"
        /// </summary>
        public static void IniciarSesion(Usuario usuario)
        {
            UsuarioActual = usuario;
        }

        /// <summary>
        /// Llama a este método para "cerrar sesión"
        /// </summary>
        public static void CerrarSesion()
        {
            UsuarioActual = null;
        }
    }
}

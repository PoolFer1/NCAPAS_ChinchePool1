using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace proyecto_v1
{
    internal class ConfiguracionApp
    {
        public static string IpServidor { get; private set; }
        public static int PuertoServidor { get; private set; }

        // Un constructor estático se ejecuta UNA SOLA VEZ
        // cuando la aplicación arranca.
        static ConfiguracionApp()
        {
            // Leemos los valores del App.config
            IpServidor = ConfigurationManager.AppSettings["IpServidor"];
            PuertoServidor = int.Parse(ConfigurationManager.AppSettings["PuertoServidor"]);
        }
    }
}

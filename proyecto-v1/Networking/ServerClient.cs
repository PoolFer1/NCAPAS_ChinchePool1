using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using Newtonsoft.Json;
using proyecto_v1.Modelos;

namespace proyecto_v1.Networking
{
    public static class ServerClient
    {
        // Envia una ClientRequest al servidor y retorna ServerResponse.
        public static ServerResponse Send(ClientRequest req, string host = "192.168.86.1", int port = 8080)
        {
            try
            {
                using TcpClient client = new TcpClient();
                client.Connect(host, port);

                using var stream = client.GetStream();
                using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
                using var reader = new StreamReader(stream, Encoding.UTF8);

                string reqJson = JsonConvert.SerializeObject(req);
                writer.WriteLine(reqJson);

                string respLine = reader.ReadLine();
                if (string.IsNullOrEmpty(respLine))
                {
                    return new ServerResponse { Exito = false, Mensaje = "Sin respuesta del servidor." };
                }

                var serverResp = JsonConvert.DeserializeObject<ServerResponse>(respLine);
                return serverResp ?? new ServerResponse { Exito = false, Mensaje = "Respuesta inválida." };
            }
            catch (Exception ex)
            {
                return new ServerResponse { Exito = false, Mensaje = "Error de conexión: " + ex.Message };
            }
        }
    }
}

using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Newtonsoft.Json;          // Necesitas el paquete NuGet Newtonsoft.Json
using ProyectoServidor.BLL;     // Para usar UsuarioBLL
using ProyectoServidor.Modelos; // Para usar ClientRequest, ServerResponse, etc.
using ProyectoServidor.DAL;     // Para diagnóstico: listar usuarios
using System.Collections.Generic;

namespace ProyectoServidor
{
    class Program
    {
        static void Main(string[] args)
        {
            // Escuchar en todas las IPs de esta máquina, en el puerto 8080
            TcpListener listener = new TcpListener(IPAddress.Any, 8080);

            // Diagnóstico rápido: listar usuarios que existen en la BD para verificar credenciales
            try
            {
                UsuarioDAL dalDiag = new UsuarioDAL();
                List<string> usuarios = dalDiag.ObtenerUsuariosParaDiagnostico();
                Console.WriteLine("Usuarios en la BD (usuario:password):");
                foreach (var up in usuarios)
                {
                    Console.WriteLine(" - " + up);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al listar usuarios para diagnóstico: " + ex.Message);
            }

            try
            {
                listener.Start();
                Console.WriteLine("Servidor iniciado en el puerto 8080. Esperando conexiones...");

                while (true)
                {
                    // Acepta un cliente nuevo (esta línea es bloqueante)
                    TcpClient client = listener.AcceptTcpClient();
                    Console.WriteLine("Cliente conectado. Iniciando hilo...");

                    // Creamos un hilo (Thread) para manejar a este cliente.
                    // Esto permite que el bucle 'while' vuelva a 'AcceptTcpClient'
                    // y esté listo para recibir a OTRO cliente inmediatamente.
                    Thread clientThread = new Thread(new ParameterizedThreadStart(ManejarCliente));
                    clientThread.Start(client);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fatal en el servidor: " + ex.Message);
            }
            finally
            {
                listener.Stop();
            }
        }

        /// <summary>
        /// Este método se ejecuta en un HILO SEPARADO por cada cliente conectado.
        /// </summary>
        static void ManejarCliente(object obj)
        {
            TcpClient client = (TcpClient)obj;
            NetworkStream stream = null;
            StreamReader reader = null;
            StreamWriter writer = null;
            int threadId = Thread.CurrentThread.ManagedThreadId;

            try
            {
                stream = client.GetStream();
                reader = new StreamReader(stream, Encoding.UTF8);
                // AutoFlush = true es importante para que los datos se envíen de inmediato
                writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

                // 1. Leer la solicitud (un JSON en una sola línea)
                string requestJson = reader.ReadLine();
                if (requestJson == null)
                {
                    Console.WriteLine($"[Hilo {threadId}] Cliente se desconectó antes de enviar datos.");
                    return;
                }

                Console.WriteLine($"[Hilo {threadId}] Recibido: {requestJson}");

                // 2. Deserializar la solicitud "Envoltorio"
                ClientRequest clientRequest = JsonConvert.DeserializeObject<ClientRequest>(requestJson);

                // Instanciamos la lógica de negocio y la respuesta que enviaremos
                UsuarioBLL bll = new UsuarioBLL();
                ServerResponse serverResponse = null;

                // 3. ----- EL ENRUTADOR (ROUTER) -----
                //    Decidimos qué hacer basándonos en el Comando
                switch (clientRequest.Comando)
                {
                    case "LOGIN":
                        // Deserializamos el *payload* (que es un JSON) a un LoginRequest
                        LoginRequest loginReq = JsonConvert.DeserializeObject<LoginRequest>(clientRequest.Payload);
                        // Procesamos el login
                        serverResponse = bll.ProcesarLogin(loginReq);
                        break;

                    case "GET_USERS":
                        // Obtenemos la lista desde la BLL
                        var listaDeUsuarios = bll.ListarUsuarios();
                        // Serializamos ESA LISTA para meterla en el payload de la respuesta
                        string listaJson = JsonConvert.SerializeObject(listaDeUsuarios);

                        serverResponse = new ServerResponse
                        {
                            Exito = true,
                            Mensaje = "Lista de usuarios obtenida",
                            Payload = listaJson // El payload es la lista en formato JSON
                        };
                        break;

                    case "INSERT_USER":
                        // Deserializamos el payload a un InsertUsuarioRequest
                        InsertUsuarioRequest insertReq = JsonConvert.DeserializeObject<InsertUsuarioRequest>(clientRequest.Payload);
                        // Procesamos la inserción
                        serverResponse = bll.ProcesarInsertarUsuario(insertReq);
                        break;
                    case "DELETE_USER":
                        // El Payload será el ID (como un int) serializado
                        int userId = JsonConvert.DeserializeObject<int>(clientRequest.Payload);
                        // Procesamos la eliminación
                        serverResponse = bll.ProcesarEliminarUsuario(userId);
                        break;
                    case "UPDATE_USER":
                        UpdateUsuarioRequest updateReq = JsonConvert.DeserializeObject<UpdateUsuarioRequest>(clientRequest.Payload);
                        serverResponse = bll.ProcesarActualizarUsuario(updateReq);
                        break;

                    default:
                        // Si el cliente envía un comando que no conocemos
                        serverResponse = new ServerResponse
                        {
                            Exito = false,
                            Mensaje = $"Comando '{clientRequest.Comando}' desconocido."
                        };
                        break;

                    case "GET_PRODUCTS":
                        // Instanciar la BLL de productos
                        ProductoBLL prodBll = new ProductoBLL();
                        List<Producto> listaProds = prodBll.ObtenerProductos();

                        string listaProdsJson = JsonConvert.SerializeObject(listaProds);

                        serverResponse = new ServerResponse
                        {
                            Exito = true,
                            Mensaje = "Productos listados",
                            Payload = listaProdsJson
                        };
                        break;

                    case "INSERT_PRODUCT":
                        Producto nuevoProd = JsonConvert.DeserializeObject<Producto>(clientRequest.Payload);
                        ProductoBLL bllProdInsert = new ProductoBLL();
                        bool insertado = bllProdInsert.CrearProducto(nuevoProd);

                        serverResponse = new ServerResponse
                        {
                            Exito = insertado,
                            Mensaje = insertado ? "Producto registrado con éxito" : "Error al registrar"
                        };
                        break;

                    case "GET_CATEGORIES":
                        ProductoBLL bllProdCat = new ProductoBLL();
                        List<string> listaCats = bllProdCat.RecuperarCategorias();

                        serverResponse = new ServerResponse
                        {
                            Exito = true,
                            Payload = JsonConvert.SerializeObject(listaCats)
                        };
                        break;

                    case "DELETE_PRODUCT":
                        DeleteProductoRequest delReq = JsonConvert.DeserializeObject<DeleteProductoRequest>(clientRequest.Payload);
                        ProductoBLL bllDel = new ProductoBLL();
                        serverResponse = bllDel.ProcesarEliminarProducto(delReq);
                        break;
                    case "UPDATE_PRODUCT":
                        UpdateProductoRequest upReq = JsonConvert.DeserializeObject<UpdateProductoRequest>(clientRequest.Payload);
                        ProductoBLL bllUp = new ProductoBLL();
                        serverResponse = bllUp.ProcesarActualizarProducto(upReq);
                        break;

                    // --- Bancos ---
                    case "GET_BANK_ACCOUNTS":
                        {
                            CuentaBLL cuentaBLL = new CuentaBLL();
                            List<ProyectoServidor.Modelos.CuentaBancaria> cuentas = cuentaBLL.ObtenerCuentas();
                            serverResponse = new ServerResponse { Exito = true, Mensaje = "Cuentas obtenidas", Payload = JsonConvert.SerializeObject(cuentas) };
                        }
                        break;

                    case "INSERT_BANK_ACCOUNT":
                        {
                            InsertCuentaRequest insCuenta = JsonConvert.DeserializeObject<InsertCuentaRequest>(clientRequest.Payload);
                            CuentaBLL cuentaBLL = new CuentaBLL();
                            bool ok = cuentaBLL.InsertarCuenta(insCuenta);
                            serverResponse = new ServerResponse { Exito = ok, Mensaje = ok ? "Cuenta insertada" : "Error al insertar" };
                        }
                        break;

                    case "DELETE_BANK_ACCOUNT":
                        {
                            int id = JsonConvert.DeserializeObject<int>(clientRequest.Payload);
                            CuentaBLL cuentaBLL = new CuentaBLL();
                            bool ok = cuentaBLL.EliminarCuenta(id);
                            serverResponse = new ServerResponse { Exito = ok, Mensaje = ok ? "Cuenta eliminada" : "No encontrada" };
                        }
                        break;

                    case "UPDATE_BANK_ACCOUNT":
                        {
                            // El payload será un objeto CuentaBancaria serializado
                            CuentaBancaria upd = JsonConvert.DeserializeObject<CuentaBancaria>(clientRequest.Payload);
                            CuentaBLL cuentaBLL = new CuentaBLL();
                            bool ok = cuentaBLL.ActualizarCuenta(upd);
                            serverResponse = new ServerResponse { Exito = ok, Mensaje = ok ? "Cuenta actualizada" : "Error al actualizar" };
                        }
                        break;

                    case "GET_TRANSACTIONS":
                        {
                            TransaccionBLL trxBLL = new TransaccionBLL();
                            List<TransaccionCab> listaTrx = trxBLL.ObtenerTransacciones();
                            serverResponse = new ServerResponse { Exito = true, Payload = JsonConvert.SerializeObject(listaTrx) };
                        }
                        break;

                    case "INSERT_TRANSACTION":
                        {
                            InsertTransaccionRequest insTrx = JsonConvert.DeserializeObject<InsertTransaccionRequest>(clientRequest.Payload);
                            TransaccionBLL trxBLL = new TransaccionBLL();
                            bool ok = trxBLL.InsertarTransaccion(insTrx);
                            serverResponse = new ServerResponse { Exito = ok, Mensaje = ok ? "Transacción insertada" : "Error al insertar transacción" };
                        }
                        break;

                    case "GET_TIPOS_TRANSACCION":
                        {
                            TransaccionBLL trxBLL = new TransaccionBLL();
                            List<TipoTransaccion> tipos = trxBLL.ObtenerTipos();
                            serverResponse = new ServerResponse 
                            { 
                                Exito = true, 
                                Mensaje = JsonConvert.SerializeObject(tipos)
                            };
                        }
                        break;

                    case "INSERT_INGRESO":
                        {
                            try
                            {
                                var ingresoData = JsonConvert.DeserializeObject<dynamic>(clientRequest.Payload);
                                decimal valor = (decimal)ingresoData["Valor"];
                                int tipoId = (int)ingresoData["TipoId"];
                                string descripcion = (string)ingresoData["Descripcion"];
                                DateTime fecha = (DateTime)ingresoData["Fecha"];
                                int idCuenta = ingresoData["IdCuenta"] != null ? (int)ingresoData["IdCuenta"] : 0;

                                TransaccionBLL trxBLL = new TransaccionBLL();
                                bool ok = trxBLL.InsertarIngreso(valor, tipoId, descripcion, fecha, idCuenta);
                                serverResponse = new ServerResponse { Exito = ok, Mensaje = ok ? "Ingreso registrado" : "Error al registrar ingreso" };
                            }
                            catch (Exception ex)
                            {
                                serverResponse = new ServerResponse { Exito = false, Mensaje = "Error al procesar ingreso: " + ex.Message };
                            }
                        }
                        break;

                    case "INSERT_EGRESO":
                        {
                            try
                            {
                                var egresoData = JsonConvert.DeserializeObject<dynamic>(clientRequest.Payload);
                                decimal valor = (decimal)egresoData["Valor"];
                                int tipoId = (int)egresoData["TipoId"];
                                string descripcion = (string)egresoData["Descripcion"];
                                DateTime fecha = (DateTime)egresoData["Fecha"];
                                int idCuenta = egresoData["IdCuenta"] != null ? (int)egresoData["IdCuenta"] : 0;

                                TransaccionBLL trxBLL = new TransaccionBLL();
                                bool ok = trxBLL.InsertarEgreso(valor, tipoId, descripcion, fecha, idCuenta);
                                serverResponse = new ServerResponse { Exito = ok, Mensaje = ok ? "Egreso registrado" : "Error al registrar egreso" };
                            }
                            catch (Exception ex)
                            {
                                serverResponse = new ServerResponse { Exito = false, Mensaje = "Error al procesar egreso: " + ex.Message };
                            }
                        }
                        break;

                    case "GET_TRANSACCIONES_REPORTE":
                        {
                            TransaccionBLL trxBLL = new TransaccionBLL();
                            List<dynamic> transacciones = trxBLL.ObtenerTransaccionesConSigno();
                            serverResponse = new ServerResponse
                            {
                                Exito = true,
                                Mensaje = JsonConvert.SerializeObject(transacciones)
                            };
                        }
                        break;

                    case "DELETE_TRANSACCION":
                        {
                            var delData = JsonConvert.DeserializeObject<dynamic>(clientRequest.Payload);
                            int idDet = (int)delData["IdDet"];

                            TransaccionBLL trxBLL = new TransaccionBLL();
                            bool ok = trxBLL.EliminarTransaccion(idDet);
                            serverResponse = new ServerResponse { Exito = ok, Mensaje = ok ? "Transacción eliminada" : "Error al eliminar" };
                        }
                        break;
                }
                // ------------------------------------

                // 4. Serializar y enviar la respuesta final al cliente
                string responseJson = JsonConvert.SerializeObject(serverResponse);
                writer.WriteLine(responseJson); // Enviar la respuesta JSON

                Console.WriteLine($"[Hilo {threadId}] Enviado: {responseJson}");
            }
            catch (JsonException jsonEx)
            {
                Console.WriteLine($"[Hilo {threadId}] Error de JSON: {jsonEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Hilo {threadId}] Error: {ex.Message}");
                // Intentar enviar un error genérico al cliente si la conexión aún es posible
                try
                {
                    var errorResponse = new ServerResponse { Exito = false, Mensaje = "Error interno del servidor." };
                    string errorJson = JsonConvert.SerializeObject(errorResponse);
                    writer.WriteLine(errorJson);
                }
                catch { /* Ignorar si no se puede enviar el error */ }
            }
            finally
            {
                // Es MUY importante cerrar todo para liberar recursos del servidor
                reader?.Close();
                writer?.Close();
                stream?.Close();
                client.Close();
                Console.WriteLine($"[Hilo {threadId}] Conexión cerrada.");
            }
        }
    }
}
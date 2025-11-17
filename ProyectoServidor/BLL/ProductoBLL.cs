using ProyectoServidor.DAL;
using ProyectoServidor.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoServidor.BLL
{
    public class ProductoBLL
    {
        private ProductoDAL dal = new ProductoDAL();

        public List<Producto> ObtenerProductos()
        {
            return dal.ListarProductos();
        }

        // Dentro de ProductoBLL
        public bool CrearProducto(Producto nuevoProd)
        {
            // Aquí podrías validar reglas de negocio antes de llamar a la DAL
            return dal.InsertarProducto(nuevoProd);
        }

        public List<string> RecuperarCategorias()
        {
            return dal.ObtenerCategorias();
        }

        public ServerResponse ProcesarEliminarProducto(DeleteProductoRequest request)
        {
            if (request.IdProd <= 0)
            {
                return new ServerResponse { Exito = false, Mensaje = "ID de producto no válido." };
            }

            // Llamamos a la DAL
            bool eliminado = dal.EliminarProducto(request.IdProd);

            if (eliminado)
            {
                return new ServerResponse { Exito = true, Mensaje = "Producto eliminado correctamente." };
            }
            else
            {
                return new ServerResponse { Exito = false, Mensaje = "No se pudo eliminar. Verifique si el producto existe." };
            }
        }

        public ServerResponse ProcesarActualizarProducto(UpdateProductoRequest request)
        {
            if (request.IdProd <= 0)
                return new ServerResponse { Exito = false, Mensaje = "ID inválido" };

            bool exito = dal.ActualizarProducto(request);

            return new ServerResponse
            {
                Exito = exito,
                Mensaje = exito ? "Producto actualizado" : "No se pudo actualizar"
            };
        }
    }
}

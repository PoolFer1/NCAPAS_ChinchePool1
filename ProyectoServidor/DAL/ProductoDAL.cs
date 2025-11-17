using Oracle.ManagedDataAccess.Client;
using ProyectoServidor.Modelos;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoServidor.DAL
{
    public class ProductoDAL
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["OracleDbConnection"].ConnectionString;

        public List<Producto> ListarProductos()
        {
            List<Producto> lista = new List<Producto>();
            string query = "SELECT ID_PROD, CODIGO_PROD, NOMBRE_PROD, PRECIO_PROD, STOCK_PROD, FECHA_PROD, CATEGORIA_PROD, MOVIMIENTO_PROD FROM PRODUCTOS ORDER BY ID_PROD ASC";

            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Producto
                            {
                                IdProd = Convert.ToInt32(reader["ID_PROD"]),
                                CodigoProd = Convert.ToInt32(reader["CODIGO_PROD"]),
                                NombreProd = reader["NOMBRE_PROD"].ToString(),
                                PrecioProd = Convert.ToInt32(reader["PRECIO_PROD"]),
                                StockProd = Convert.ToInt32(reader["STOCK_PROD"]),
                                FechaProd = Convert.ToDateTime(reader["FECHA_PROD"]),
                                CategoriaProd = reader["CATEGORIA_PROD"].ToString(),
                                MovimientoProd = reader["MOVIMIENTO_PROD"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en ProductoDAL.ListarProductos: " + ex.Message);
                return new List<Producto>();
            }
            return lista;
        }


        public bool InsertarProducto(Producto prod)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    // Nota: ID_PROD es auto-incrementable, no lo enviamos.
                    string query = "INSERT INTO PRODUCTOS (CODIGO_PROD, NOMBRE_PROD, PRECIO_PROD, STOCK_PROD, FECHA_PROD, CATEGORIA_PROD, MOVIMIENTO_PROD) " +
                                   "VALUES (:cod, :nom, :pre, :stk, :fec, :cat, :mov)";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("cod", prod.CodigoProd));
                        cmd.Parameters.Add(new OracleParameter("nom", prod.NombreProd));
                        cmd.Parameters.Add(new OracleParameter("pre", prod.PrecioProd));
                        cmd.Parameters.Add(new OracleParameter("stk", prod.StockProd));
                        cmd.Parameters.Add(new OracleParameter("fec", prod.FechaProd));
                        cmd.Parameters.Add(new OracleParameter("cat", prod.CategoriaProd));
                        cmd.Parameters.Add(new OracleParameter("mov", prod.MovimientoProd)); // Aquí llegará "ALTA"

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error DAL InsertarProducto: " + ex.Message);
                return false;
            }
        }

        // 2. MÉTODO PARA OBTENER CATEGORÍAS ÚNICAS
        public List<string> ObtenerCategorias()
        {
            List<string> categorias = new List<string>();
            string query = "SELECT DISTINCT CATEGORIA_PROD FROM PRODUCTOS WHERE CATEGORIA_PROD IS NOT NULL ORDER BY CATEGORIA_PROD";

            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    using (OracleCommand cmd = new OracleCommand(query, con))
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            categorias.Add(reader.GetString(0));
                        }
                    }
                }
            }
            catch (Exception ex) { Console.WriteLine("Error DAL Categorias: " + ex.Message); }
            return categorias;
        }

        public bool EliminarProducto(int idProducto)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    string query = "DELETE FROM PRODUCTOS WHERE ID_PROD = :p_id";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        cmd.Parameters.Add(new OracleParameter("p_id", idProducto));

                        int filasAfectadas = cmd.ExecuteNonQuery();
                        return (filasAfectadas > 0);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error DAL EliminarProducto: " + ex.Message);
                return false;
            }
        }
        public bool ActualizarProducto(UpdateProductoRequest prod)
        {
            try
            {
                using (OracleConnection con = new OracleConnection(connectionString))
                {
                    con.Open();
                    // 1. AGREGAMOS 'FECHA_PROD = :fec' A LA CONSULTA
                    string query = "UPDATE PRODUCTOS SET " +
                                   "CODIGO_PROD = :cod, " +
                                   "NOMBRE_PROD = :nom, " +
                                   "PRECIO_PROD = :pre, " +
                                   "STOCK_PROD = :stk, " +
                                   "CATEGORIA_PROD = :cat, " +   // <--- ¡Ojo con la coma extra aquí!
                                   "FECHA_PROD = :fec " +        // <--- NUEVA LÍNEA
                                   "WHERE ID_PROD = :id";

                    using (OracleCommand cmd = new OracleCommand(query, con))
                    {
                        // 2. AGREGAMOS LOS PARÁMETROS
                        cmd.Parameters.Add(new OracleParameter("cod", prod.CodigoProd));
                        cmd.Parameters.Add(new OracleParameter("nom", prod.NombreProd));
                        cmd.Parameters.Add(new OracleParameter("pre", prod.PrecioProd));
                        cmd.Parameters.Add(new OracleParameter("stk", prod.StockProd));
                        cmd.Parameters.Add(new OracleParameter("cat", prod.CategoriaProd));

                        // 3. PARÁMETRO DE FECHA (Asegúrate que prod.FechaProd exista en tu modelo)
                        cmd.Parameters.Add(new OracleParameter("fec", prod.FechaProd));

                        cmd.Parameters.Add(new OracleParameter("id", prod.IdProd));

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error DAL ActualizarProducto: " + ex.Message);
                return false;
            }
        }

    }
}

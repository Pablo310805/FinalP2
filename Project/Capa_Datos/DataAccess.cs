using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Capa_Datos
{
    public class DataAccess
    {
        private string connectionString = "Server=LAPTOP-LGTLTGKR\\SQL;Database=store;Integrated Security=True;TrustServerCertificate=True;";

        public static bool ValidarLogin(string usuario, string contraseña)
        {
            using (SqlConnection conn = new SqlConnection("Server=LAPTOP-LGTLTGKR\\SQL;Database=store;Integrated Security=True;TrustServerCertificate=True;"))
            using (SqlCommand cmd = new SqlCommand("sp_ValidarLogin", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@contraseña", contraseña);

                conn.Open();
                int resultado = (int)cmd.ExecuteScalar();
                return resultado > 0;
            }
        }

        public DataTable ObtenerProductos()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("EXEC sp_ListarProductos", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable ObtenerProductosVenta()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("EXEC sp_ListarProductosVenta", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void InsertarProducto(string nombre, decimal precio, int stock)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_InsertarProducto", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    cmd.Parameters.AddWithValue("@Precio", precio);
                    cmd.Parameters.AddWithValue("@Stock", stock);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void EditarProducto(string nombre, decimal precio, int stock)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_EditarProducto", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    cmd.Parameters.AddWithValue("@Precio", precio);
                    cmd.Parameters.AddWithValue("@Stock", stock);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void ActuzalizarStock(string nombre, int Cantidad)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_ActualizarStock", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nombre", nombre);
                    cmd.Parameters.AddWithValue("@Cantidad", Cantidad);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void EliminarProducto(string nombre)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_EliminarProducto", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Nombre", nombre);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool VerificacionStock(int idProducto, int cantidad)
        {
            bool exito = false;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_VerificarYRestarStock", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IdProducto", idProducto);
                cmd.Parameters.AddWithValue("@Cantidad", cantidad);

                SqlParameter paramExito = new SqlParameter("@Exito", SqlDbType.Bit)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(paramExito);

                con.Open();
                cmd.ExecuteNonQuery();

                exito = Convert.ToBoolean(paramExito.Value);
            }

            return exito;
        }

        public int RegistrarVenta( DateTime fecha, decimal total, DataTable carrito)
        {
            int idVenta = 0;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlTransaction trans = con.BeginTransaction())
                {
                    try
                    {
                        // Insertar la venta
                        using (SqlCommand cmd = new SqlCommand("sp_InsertarVenta", con, trans))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@Fecha", fecha);
                            cmd.Parameters.AddWithValue("@Total", total);


                            SqlParameter outputIdParam = new SqlParameter("@IdVenta", SqlDbType.Int)
                            {
                                Direction = ParameterDirection.Output
                            };
                            cmd.Parameters.Add(outputIdParam);


                            cmd.ExecuteNonQuery();


                            idVenta = Convert.ToInt32(outputIdParam.Value);
                        }

                        // Insertar los detalles de la venta
                        foreach (DataRow fila in carrito.Rows)
                        {
                            int idProducto = Convert.ToInt32(fila["IdProducto"]);
                            int cantidad = Convert.ToInt32(fila["Cantidad"]);
                            decimal subtotal = Convert.ToDecimal(fila["Subtotal"]);

                            using (SqlCommand cmdDetalle = new SqlCommand("sp_InsertarDetalleVenta", con, trans))
                            {
                                cmdDetalle.CommandType = CommandType.StoredProcedure;
                                cmdDetalle.Parameters.AddWithValue("@IdVenta", idVenta);
                                cmdDetalle.Parameters.AddWithValue("@IdProducto", idProducto);
                                cmdDetalle.Parameters.AddWithValue("@Cantidad", cantidad);
                                cmdDetalle.Parameters.AddWithValue("@Subtotal", subtotal);
                                cmdDetalle.ExecuteNonQuery();
                            }
                        }

                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }

            return idVenta;
        }

        public void AgregarUsuarios(string Nombre, string Contraseña)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_CrearUsuario", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NombreUsuario", Nombre);
                    cmd.Parameters.AddWithValue("@Contraseña", Contraseña);


                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable ObtenerProductosVendidosHoy()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("EXEC sp_ProductosMasVendidos", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public decimal ObtenerTotalVentasDia()
        {
            decimal totalVentasHoy = 0;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_VentasDia", con);
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter totalVentasParam = new SqlParameter("@TotalVentasHoy", SqlDbType.Decimal);
                totalVentasParam.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(totalVentasParam);

                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery(); 

                    if (totalVentasParam.Value != DBNull.Value)
                    {
                        totalVentasHoy = Convert.ToDecimal(totalVentasParam.Value);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al obtener el total de ventas del día: {ex.Message}");
                }
                finally
                {
                    if (con.State == ConnectionState.Open)
                    {
                        con.Close();
                    }
                }
            }

            return totalVentasHoy;
        }

        public DataTable ObtenerProductosVendidos() 
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("EXEC sp_ProductosMasVendidosSiempre", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable CargarVentasPorPeriodo(DateTime inicio, DateTime fin)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_VentasPorPeriodo", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FechaInicio", inicio);
                cmd.Parameters.AddWithValue("@FechaFin", fin);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

    }

}
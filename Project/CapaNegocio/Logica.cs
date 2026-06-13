using Capa_Datos;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Diagnostics.Contracts;

namespace CapaNegocio
{
    public class Logica
    {
        private DataAccess data = new DataAccess();

        public bool Login(string usuario, string contraseña)
        {
            return DataAccess.ValidarLogin(usuario, contraseña);
        }

       

        public DataTable ListarProductos()
        {
            return data.ObtenerProductos();
        }

        public void AgregarProducto(string nombre, decimal precio, int stock)
        {
            data.InsertarProducto(nombre, precio, stock);
        }

        public void EditarProductos(string nombre, decimal precio, int stock) 
        {
            data.EditarProducto(nombre, precio, stock);
        }

        public void ActualizarStock(string nombre, int cantidad)
        {
            data.ActuzalizarStock(nombre, cantidad);
        }

        public void Eliminar(string nombre)
        {
            data.EliminarProducto(nombre);
        }

        public DataTable ListarProductosVenta()
        {
            return data.ObtenerProductosVenta();
        }

        public bool Verificacion(int idProducto, int cantidad)
        {
            return data.VerificacionStock(idProducto, cantidad);
        }

        public int FinalizarVenta(DateTime fecha, decimal total, DataTable carrito)
        {
            return data.RegistrarVenta(fecha, total, carrito);
        }

        public void Agregar(String Nombre, String Contraseña)
        {
            data.AgregarUsuarios(Nombre, Contraseña);
        }

        public DataTable ObtenerProductosVendidosHoy() 
        {
            return data.ObtenerProductosVendidosHoy(); 
        }

        public decimal VentasDia()
        {
            return data.ObtenerTotalVentasDia();
        }

        public DataTable ObtenerProductosVendidos()
        {
            return data.ObtenerProductosVendidos();
        }

        public DataTable VentasPeridodo( DateTime inicio, DateTime fin)
        {
            return data.CargarVentasPorPeriodo(inicio, fin);
        }
    }
}

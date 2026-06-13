using CapaNegocio;
using System;
using System.Data;
using System.Diagnostics;
using System.IO;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Layout.Borders;

namespace Presentacion
{
    public partial class Ventas : Form
    {
        public Ventas()
        {
            InitializeComponent();
        }

        DataTable carrito = new DataTable();
        CapaNegocio.Logica negocio = new CapaNegocio.Logica();

        private void CargarProductos()
        {


            dgvProductos.DataSource = negocio.ListarProductosVenta();
        }

        private void Ventas_Load(object sender, EventArgs e)
        {
            CargarProductos();
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            carrito.Columns.Add("IdProducto", typeof(int));
            carrito.Columns.Add("Nombre", typeof(string));
            carrito.Columns.Add("Precio", typeof(decimal));
            carrito.Columns.Add("Cantidad", typeof(int));
            carrito.Columns.Add("Subtotal", typeof(decimal));


            dgvCarrito.DataSource = carrito;
            dgvCarrito.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void CalcularTotal()
        {
            decimal total = 0;

            foreach (DataRow row in carrito.Rows)
            {
                total += Convert.ToDecimal(row["Subtotal"]);
            }

            TxtTotal.Text = total.ToString();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow != null)
            {
                DataGridViewRow fila = dgvProductos.CurrentRow;

                int id = Convert.ToInt32(fila.Cells["IdProducto"].Value);
                string nombre = fila.Cells["Nombre"].Value.ToString();
                decimal precio = Convert.ToDecimal(fila.Cells["Precio"].Value);
                int cantidad = (int)nudCantidad.Value;
                decimal subtotal = precio * cantidad;
                if (negocio.Verificacion(id, cantidad))
                {
                    carrito.Rows.Add(id, nombre, precio, cantidad, subtotal);
                    CalcularTotal();
                    CargarProductos();
                }
                else
                {
                    MessageBox.Show("Stock insuficiente para el producto seleccionado.", "Sin stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            if (carrito.Rows.Count == 0)
            {
                MessageBox.Show("No hay productos en el carrito.");
                return;
            }
            decimal totalVenta = Convert.ToDecimal(TxtTotal.Text);
            DateTime fecha = DateTime.Now;

            int idVenta = negocio.FinalizarVenta(fecha, totalVenta, carrito);

            GenerarFacturaPDF(carrito, idVenta, fecha, totalVenta);


            carrito.Clear();
            CalcularTotal();
        }

        public void GenerarFacturaPDF(DataTable carrito, int idVenta, DateTime fecha, decimal total)
        {
            // Ruta donde se guardarán las facturas
            string carpetaFacturas = @"C:\Users\18492\Documents\FACTURAS";


            if (!Directory.Exists(carpetaFacturas))
            {
                Directory.CreateDirectory(carpetaFacturas);
            }


            string ruta = Path.Combine(carpetaFacturas, $"Factura_{idVenta}.pdf");

            using (PdfWriter writer = new PdfWriter(ruta))
            {
                using (PdfDocument pdf = new PdfDocument(writer))
                {
                    using (Document document = new Document(pdf))
                    {
                        // Título
                        document.Add(new Paragraph("Factura de Venta")
                            .SetTextAlignment(TextAlignment.CENTER)
                            .SetFontSize(18));

                        document.Add(new Paragraph($"ID Venta: {idVenta}"));
                        document.Add(new Paragraph($"Fecha: {fecha.ToString("dd/MM/yyyy HH:mm")}"));
                        document.Add(new Paragraph(" "));

                        Table tabla = new Table(5).UseAllAvailableWidth();
                        tabla.AddHeaderCell("Producto");
                        tabla.AddHeaderCell("Precio");
                        tabla.AddHeaderCell("Cantidad");
                        tabla.AddHeaderCell("Subtotal");
                        tabla.AddHeaderCell("ID Producto");

                        foreach (DataRow fila in carrito.Rows)
                        {
                            tabla.AddCell(fila["Nombre"].ToString());
                            tabla.AddCell(Convert.ToDecimal(fila["Precio"]).ToString("C"));
                            tabla.AddCell(fila["Cantidad"].ToString());
                            tabla.AddCell(Convert.ToDecimal(fila["Subtotal"]).ToString("C"));
                            tabla.AddCell(fila["IdProducto"].ToString());
                        }

                        document.Add(tabla);
                        document.Add(new Paragraph(" "));


                        Text totalTexto = new Text("Total Venta: " + total.ToString("C"));
                        document.Add(new Paragraph(totalTexto));


                        document.Close();
                    }
                }
            }

            Process.Start(new ProcessStartInfo(ruta) { UseShellExecute = true });
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Principal frmprincipal = new Principal();
            frmprincipal.Show();
            this.Hide();
        }
    }
}

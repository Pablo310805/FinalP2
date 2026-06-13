using CapaNegocio;

namespace Presentacion
{
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();
        }

        private void Principal_Load(object sender, EventArgs e)
        {
            CargarProductos();
            dataProductosVendidos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        CapaNegocio.Logica negocio = new CapaNegocio.Logica();
        private void CargarProductos()
        {
            dataProductosVendidos.DataSource = negocio.ObtenerProductosVendidosHoy();

            decimal Productos = negocio.VentasDia();

            txtTotal.Text = Convert.ToString(Productos);
        }

        private void irAVentasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Ventas frmventas = new Ventas();
            frmventas.Show();
            this.Hide();
        }

        private void irAProductosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Productos frmproductos = new Productos();
            frmproductos.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void irAReportesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Reportes frmreportes = new Reportes();
            frmreportes.Show();
            this.Hide();
        }
    }
}

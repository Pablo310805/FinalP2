using System;
using CapaNegocio;
namespace Presentacion
{
    public partial class Reportes : Form
    {
        public Reportes()
        {
            InitializeComponent();
        }

        Principal frmprincipal = new Principal();
        CapaNegocio.Logica negocio = new CapaNegocio.Logica();
        private void button2_Click_1(object sender, EventArgs e)
        {
            frmprincipal.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            
            frmprincipal.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DateTime inicio = FechaInicio.Value.Date;
            DateTime fin = FechaFin.Value.Date;
            dataPeriodo.DataSource = negocio.VentasPeridodo(inicio, fin);
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void Reportes_Load(object sender, EventArgs e)
        {
            dataProductos.DataSource = negocio.ObtenerProductosVendidos();
        }
    }
}

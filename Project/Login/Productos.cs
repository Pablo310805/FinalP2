using CapaNegocio;

namespace Presentacion
{
    public partial class Productos : Form
    {
        public Productos()
        {
            InitializeComponent();
        }

        private void Principal_Load(object sender, EventArgs e)
        {
            CargarProductos();
            Dataproductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        CapaNegocio.Logica negocio = new CapaNegocio.Logica();
        private void CargarProductos()
        {


            Dataproductos.DataSource = negocio.ListarProductos();

        }

        private void DataProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = Dataproductos.Rows[e.RowIndex];

                txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
                txtPrecio.Text = fila.Cells["Precio"].Value.ToString();
                txtStock.Text = fila.Cells["Stock"].Value.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombre.Text;
                decimal precio = Convert.ToDecimal(txtPrecio.Text);
                int stock = Convert.ToInt32(txtStock.Text);

                negocio.AgregarProducto(nombre, precio, stock);

                MessageBox.Show("Producto insertado correctamente.");
                CargarProductos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al insertar: " + ex.Message);
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombre.Text;
                decimal precio = Convert.ToDecimal(txtPrecio.Text);
                int stock = Convert.ToInt32(txtStock.Text);

                negocio.EditarProductos(nombre, precio, stock);
                MessageBox.Show("Actualizacion del producto hecho exitosamente");
                CargarProductos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al Actualizar" + ex.Message);
            }



        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombre.Text;
                negocio.Eliminar(nombre);
                MessageBox.Show("Producto Deshabilitado");
                CargarProductos();
                LimpiarCampos();

            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo Deshabilitar el producto:" + ex.Message);
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Principal frmprincipal = new Principal();
            frmprincipal.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                string nombre = txtNombre.Text;
                int cantidad = Convert.ToInt32(txtStock.Text);

                negocio.ActualizarStock(nombre, cantidad);
                MessageBox.Show("Actualizacion del producto hecho exitosamente");
                CargarProductos();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al Actualizar" + ex.Message);
            }
        }
    }
}

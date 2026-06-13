using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaNegocio;
using Login;

namespace Presentacion
{
    public partial class registrarse : Form
    {
        public registrarse()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String Nombre = txtUsuario.Text;
            String Contraseña = txtContraseña.Text;

            CapaNegocio.Logica negocio = new CapaNegocio.Logica();

            negocio.Agregar(Nombre, Contraseña);
            MessageBox.Show("Registro exitoso", "Bienvenido", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Inicio frmInicio = new Inicio();
            frmInicio.Show();
            this.Hide();


        }
    }
}

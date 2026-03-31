using Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Presentacion
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAtras_Click(object sender, EventArgs e)
        {
            // Mostrar Form1 nuevamente
            foreach (Form frm in Application.OpenForms)
            {
                if (frm is Form1)
                {
                    frm.Show();
                    break;
                }
            }

            // Cerrar Form2
            this.Close();
        }


        void LimpiarCampos()
        {
            Idcond.Text = "";
            Nombre.Text = "";
            Idcond .Focus();
        }
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            AccesoLogica negocio = new AccesoLogica();
            int idcond = Int32.Parse(Idcond.Text);
            string nombreC = Nombre.Text;
            string tipoLic = TipoLic.Text;
            int idVehiculo = Int32.Parse(IdVehiculo.Text);
            int idTipoConductor = Int32.Parse(IdTipoConductor.Text);
            int resultado = negocio.InsertConductor(idcond, nombreC, tipoLic , idVehiculo, idTipoConductor);

            if (resultado > 0)
                lblMensaje.Text = "Nuevo registro agregado satisfactoriamente";
            else
                lblMensaje.Text = "Id ya existe , agrege otro o no se insertara";

            negocio = null;
            LimpiarCampos();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnconductores_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = AccesoLogica.ObtenerConductores();
        }

    }
}

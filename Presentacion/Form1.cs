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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        void LimpiarCampos()
        {
            Idtipo.Text = "";
            Nombre.Text = "";
            Idtipo.Focus();
        }
        private void Registrar_Click(object sender, EventArgs e)
        {
            AccesoLogica negocio = new AccesoLogica();
            int idtipo = Int32.Parse(Idtipo.Text);
            string nombretipo = Nombre.Text;
            int resultado = negocio.Insert(idtipo, nombretipo);

            if (resultado > 0)
                lblMensaje.Text = "Nuevo registro agregado satisfactoriamente";
            else
                lblMensaje.Text = "Id ya existe , agrege otro o no se insertara";

            negocio = null;
            LimpiarCampos();
        }

        private void btnListarTipo_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = AccesoLogica.ObtenerTiposVehiculo();

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(Idtipo.Text, out int idtipo))
            {
                lblMensaje.Text = "Selecciona un registro de la tabla primero.";
                return;
            }

            string nombretipo = Nombre.Text.Trim();

            if (string.IsNullOrEmpty(nombretipo))
            {
                lblMensaje.Text = "El nombre no puede estar vacío.";
                return;
            }

            AccesoLogica negocioactualizar = new AccesoLogica();
            int resultadoActualizar = negocioactualizar.Update(idtipo, nombretipo);

            if (resultadoActualizar > 0)
            {
                lblMensaje.Text = "Registro Actualizado";
            }
            else
            {
                lblMensaje.Text = "Registro no actualizado";
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(Idtipo.Text, out int idtipo))
            {
                lblMensaje.Text = "Selecciona un ID no puedes eliminar un id que no existe.";
                return;
            }
            AccesoLogica negocioeliminar = new AccesoLogica();

            int resultadoeliminar = negocioeliminar.delete(idtipo);
            if (resultadoeliminar > 0)
            {
                lblMensaje.Text = "Registro Eliminado";
            }
            else
            {
                lblMensaje.Text = "Registro no Eliminado";
                negocioeliminar = null;
            }
        }

        private void btnEconductores_Click(object sender, EventArgs e)
        {
            Form2 frmConductor = new Form2();
            frmConductor.Show(); this.Hide();
            
        }
    }
}

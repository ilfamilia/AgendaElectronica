using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using AgendaElectronica.Data;

namespace AgendaElectronica
{
    public partial class frmAgenda : Form
    {

        private ContactoDAL contactoDAL = new ContactoDAL();
        private int idContactoSeleccionado = 0;
        public frmAgenda()
        {
            InitializeComponent();

            cmbGenero.Items.Add("Masculino");
            cmbGenero.Items.Add("Femenino");

            cmbEstadoCivil.Items.Add("Soltero");
            cmbEstadoCivil.Items.Add("Casado");
            cmbEstadoCivil.Items.Add("Divorciado");
            cmbEstadoCivil.Items.Add("Viudo");

            cmbGenero.SelectedIndex = 0;
            cmbEstadoCivil.SelectedIndex = 0;

            CargarContactos();
        }

        private void CargarContactos()
        {
            dgvContactos.DataSource = null;
            dgvContactos.DataSource = contactoDAL.Listar();

            dgvContactos.Columns["IdContacto"].HeaderText = "ID";
            dgvContactos.Columns["FechaNacimiento"].HeaderText = "Fecha de nacimiento";
            dgvContactos.Columns["EstadoCivil"].HeaderText = "Estado civil";
        }

        private void LimpiarFormulario()
        {
            idContactoSeleccionado = 0;

            txtNombre.Clear();
            txtApellido.Clear();
            dtpFechaNacimiento.Value = DateTime.Today;
            txtDireccion.Clear();
            cmbGenero.SelectedIndex = 0;
            cmbEstadoCivil.SelectedIndex = 0;
            txtMovil.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();

            dgvContactos.ClearSelection();

            txtNombre.Focus();
        }

        private void dgvContactos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow fila = dgvContactos.Rows[e.RowIndex];

            idContactoSeleccionado = Convert.ToInt32(fila.Cells["IdContacto"].Value);

            txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
            txtApellido.Text = fila.Cells["Apellido"].Value.ToString();
            dtpFechaNacimiento.Value = Convert.ToDateTime(fila.Cells["FechaNacimiento"].Value);
            txtDireccion.Text = fila.Cells["Direccion"].Value.ToString();
            cmbGenero.Text = fila.Cells["Genero"].Value.ToString();
            cmbEstadoCivil.Text = fila.Cells["EstadoCivil"].Value.ToString();
            txtMovil.Text = fila.Cells["Movil"].Value.ToString();
            txtTelefono.Text = fila.Cells["Telefono"].Value.ToString();
            txtCorreo.Text = fila.Cells["Correo"].Value.ToString();
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }
    }
}

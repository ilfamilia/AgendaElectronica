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
    }
}

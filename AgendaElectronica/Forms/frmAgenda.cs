using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AgendaElectronica
{
    public partial class frmAgenda : Form
    {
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
        }
    }
}

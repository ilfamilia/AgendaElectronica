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
using AgendaElectronica.Models;
using AgendaElectronica.Helpers;

namespace AgendaElectronica
{
    public partial class frmAgenda : Form
    {

        private ContactoDAL contactoDAL = new ContactoDAL();
        private int idContactoSeleccionado = 0;
        private Panel tarjetaSeleccionada = null;
     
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

            //CargarContactos();
            CargarTarjetasContactos();
        }

        private void CargarContactos()
        {
            try
            {
                MostrarContactosEnTabla(contactoDAL.Listar());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los contactos: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

            if (tarjetaSeleccionada != null)
            {
                tarjetaSeleccionada.BackColor = Color.WhiteSmoke;
                tarjetaSeleccionada = null;
            }
        }

        private Contacto ObtenerContactoDesdeFormulario()
        {
            Contacto contacto = new Contacto();

            contacto.IdContacto = idContactoSeleccionado;
            contacto.Nombre = txtNombre.Text.Trim();
            contacto.Apellido = txtApellido.Text.Trim();
            contacto.FechaNacimiento = dtpFechaNacimiento.Value.Date;
            contacto.Direccion = txtDireccion.Text.Trim();
            contacto.Genero = cmbGenero.Text;
            contacto.EstadoCivil = cmbEstadoCivil.Text;
            contacto.Movil = txtMovil.Text.Trim();
            contacto.Telefono = txtTelefono.Text.Trim();
            contacto.Correo = txtCorreo.Text.Trim();

            return contacto;
        }

        private bool DatosValidos()
        {
            if (Validaciones.EstaVacio(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar el nombre.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtNombre.Focus();
                return false;
            }

            if (Validaciones.EstaVacio(txtApellido.Text))
            {
                MessageBox.Show("Debe ingresar el apellido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtApellido.Focus();
                return false;
            }

            if (!Validaciones.CorreoValido(txtCorreo.Text))
            {
                MessageBox.Show("El correo electrónico no tiene un formato válido.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtCorreo.Focus();
                return false;
            }

            return true;
        }

        private void MostrarContactosEnTabla(List<Contacto> contactos)
        {
            dgvContactos.DataSource = null;
            dgvContactos.DataSource = contactos;

            ConfigurarTabla();
        }

        private void ConfigurarTabla()
        {
            dgvContactos.AutoGenerateColumns = true;
            dgvContactos.ReadOnly = true;
            dgvContactos.AllowUserToAddRows = false;
            dgvContactos.AllowUserToDeleteRows = false;
            dgvContactos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvContactos.MultiSelect = false;
            dgvContactos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvContactos.RowHeadersVisible = false;

            dgvContactos.Columns["IdContacto"].HeaderText = "ID";
            dgvContactos.Columns["Nombre"].HeaderText = "Nombre";
            dgvContactos.Columns["Apellido"].HeaderText = "Apellido";
            dgvContactos.Columns["FechaNacimiento"].HeaderText = "Fecha nacimiento";
            dgvContactos.Columns["Direccion"].HeaderText = "Dirección";
            dgvContactos.Columns["Genero"].HeaderText = "Género";
            dgvContactos.Columns["EstadoCivil"].HeaderText = "Estado civil";
            dgvContactos.Columns["Movil"].HeaderText = "Móvil";
            dgvContactos.Columns["Telefono"].HeaderText = "Teléfono";
            dgvContactos.Columns["Correo"].HeaderText = "Correo";

            dgvContactos.Columns["FechaNacimiento"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void CrearTarjetaDePrueba()
        {
            flpContactos.Controls.Clear();

            Contacto contacto = new Contacto();

            contacto.IdContacto = 1;
            contacto.Nombre = "Juan";
            contacto.Apellido = "Pérez";
            contacto.Movil = "809-555-0101";
            contacto.Correo = "juan.perez@correo.com";

            Panel tarjeta = CrearTarjetaContacto(contacto);

            flpContactos.Controls.Add(tarjeta);
        }

        private Panel CrearTarjetaContacto(Contacto contacto)
        {
            Panel tarjeta = new Panel();

            tarjeta.Width = flpContactos.ClientSize.Width - 25;
            tarjeta.Height = 95;
            tarjeta.BackColor = Color.WhiteSmoke;
            tarjeta.Margin = new Padding(5);
            tarjeta.BorderStyle = BorderStyle.FixedSingle;
            tarjeta.Cursor = Cursors.Hand;
            tarjeta.Tag = contacto;

            Label lblNombreCompleto = new Label();
            lblNombreCompleto.Text = contacto.Nombre + " " + contacto.Apellido;
            lblNombreCompleto.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblNombreCompleto.Location = new Point(12, 10);
            lblNombreCompleto.AutoSize = true;
            lblNombreCompleto.Tag = contacto;
            lblNombreCompleto.Cursor = Cursors.Hand;

            Label lblMovil = new Label();
            lblMovil.Text = "Móvil: " + contacto.Movil;
            lblMovil.Font = new Font("Segoe UI", 9);
            lblMovil.Location = new Point(12, 38);
            lblMovil.AutoSize = true;
            lblMovil.Tag = contacto;
            lblMovil.Cursor = Cursors.Hand;

            Label lblCorreo = new Label();
            lblCorreo.Text = "Correo: " + contacto.Correo;
            lblCorreo.Font = new Font("Segoe UI", 9);
            lblCorreo.Location = new Point(12, 62);
            lblCorreo.AutoSize = true;
            lblCorreo.Tag = contacto;
            lblCorreo.Cursor = Cursors.Hand;

            tarjeta.Click += TarjetaContacto_Click;
            lblNombreCompleto.Click += TarjetaContacto_Click;
            lblMovil.Click += TarjetaContacto_Click;
            lblCorreo.Click += TarjetaContacto_Click;

            tarjeta.Controls.Add(lblNombreCompleto);
            tarjeta.Controls.Add(lblMovil);
            tarjeta.Controls.Add(lblCorreo);

            return tarjeta;
        }

        private void CargarTarjetasContactos()
        {
            try
            {
                MostrarTarjetasContactos(contactoDAL.Listar());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar las tarjetas de contactos: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SeleccionarContacto(Contacto contacto)
        {
            idContactoSeleccionado = contacto.IdContacto;

            txtNombre.Text = contacto.Nombre;
            txtApellido.Text = contacto.Apellido;
            dtpFechaNacimiento.Value = contacto.FechaNacimiento;
            txtDireccion.Text = contacto.Direccion;
            cmbGenero.Text = contacto.Genero;
            cmbEstadoCivil.Text = contacto.EstadoCivil;
            txtMovil.Text = contacto.Movil;
            txtTelefono.Text = contacto.Telefono;
            txtCorreo.Text = contacto.Correo;
        }

        private void ResaltarTarjeta(Panel tarjeta)
        {
            if (tarjetaSeleccionada != null)
            {
                tarjetaSeleccionada.BackColor = Color.WhiteSmoke;
            }

            tarjetaSeleccionada = tarjeta;
            tarjetaSeleccionada.BackColor = Color.LightBlue;
        }

        private void MostrarTarjetasContactos(List<Contacto> contactos)
        {
            flpContactos.Controls.Clear();

            foreach (Contacto contacto in contactos)
            {
                Panel tarjeta = CrearTarjetaContacto(contacto);
                flpContactos.Controls.Add(tarjeta);
            }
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

        private void btnGuardar_Click(object sender, EventArgs e)
        {

            if (!DatosValidos())
            {
                return;
            }

            try
            {
                Contacto contacto = ObtenerContactoDesdeFormulario();

                contactoDAL.Insertar(contacto);

                CargarTarjetasContactos();
                LimpiarFormulario();

                MessageBox.Show("Contacto guardado correctamente.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar el contacto: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idContactoSeleccionado == 0)
            {
                MessageBox.Show("Debe seleccionar un contacto para modificar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            if (!DatosValidos())
            {
                return;
            }

            try
            {
                Contacto contacto = ObtenerContactoDesdeFormulario();

                contactoDAL.Modificar(contacto);

                CargarTarjetasContactos();
                LimpiarFormulario();

                MessageBox.Show("Contacto modificado correctamente.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar el contacto: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idContactoSeleccionado == 0)
            {
                MessageBox.Show("Debe seleccionar un contacto para eliminar.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            DialogResult resultado = MessageBox.Show(
                "¿Está seguro de que desea eliminar este contacto?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resultado == DialogResult.No)
            {
                return;
            }

            try
            {
                contactoDAL.Eliminar(idContactoSeleccionado);

                CargarTarjetasContactos();
                LimpiarFormulario();

                MessageBox.Show("Contacto eliminado correctamente.", "Información",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar el contacto: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                string textoBusqueda = txtBuscar.Text.Trim();

                if (string.IsNullOrWhiteSpace(textoBusqueda))
                {
                    CargarTarjetasContactos();
                    return;
                }

                MostrarTarjetasContactos(contactoDAL.Buscar(textoBusqueda));
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al buscar contactos: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            CargarTarjetasContactos();
            LimpiarFormulario();
        }

        private void TarjetaContacto_Click(object sender, EventArgs e)
        {
            Control control = sender as Control;

            if (control == null || control.Tag == null)
            {
                return;
            }

            Contacto contacto = control.Tag as Contacto;

            if (contacto == null)
            {
                return;
            }

            Panel tarjeta = control as Panel;

            if (tarjeta == null)
            {
                tarjeta = control.Parent as Panel;
            }

            if (tarjeta != null)
            {
                ResaltarTarjeta(tarjeta);
            }

            SeleccionarContacto(contacto);
        }
    }
}

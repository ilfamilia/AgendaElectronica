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

        private readonly Color colorAzulOscuro = Color.FromArgb(15, 23, 42);
        private readonly Color colorAzulGrisaceo = Color.FromArgb(51, 65, 85);
        private readonly Color colorAzulGrisClaro = Color.FromArgb(148, 163, 184);
        private readonly Color colorGrisClaro = Color.FromArgb(226, 232, 240);
        private readonly Color colorFondoClaro = Color.FromArgb(248, 250, 252);
        private readonly Color colorBlanco = Color.White;

        private readonly Font fuenteTitulo = new Font("Segoe UI", 22, FontStyle.Bold);
        private readonly Font fuenteLabel = new Font("Segoe UI", 10, FontStyle.Regular);
        private readonly Font fuenteCampo = new Font("Segoe UI", 10, FontStyle.Regular);
        private readonly Font fuenteBoton = new Font("Segoe UI", 10, FontStyle.Bold);
        private readonly Font fuenteTarjetaTitulo = new Font("Segoe UI", 11, FontStyle.Bold);
        private readonly Font fuenteTarjetaDetalle = new Font("Segoe UI", 9, FontStyle.Regular);

        public frmAgenda()
        {
            InitializeComponent();

            AplicarEstilosGenerales();
            AplicarEstiloEncabezado();
            AplicarEstiloGroupBox();
            AplicarEstiloCampos();
            AplicarEstiloBotones();

            cmbGenero.Items.Add("Masculino");
            cmbGenero.Items.Add("Femenino");

            cmbEstadoCivil.Items.Add("Soltero/a");
            cmbEstadoCivil.Items.Add("Casado/a");
            cmbEstadoCivil.Items.Add("Divorciado/a");
            cmbEstadoCivil.Items.Add("Viudo/a");

            cmbGenero.SelectedIndex = 0;
            cmbEstadoCivil.SelectedIndex = 0;

            CargarTarjetasContactos();
            ActualizarEstadoBotones();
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

            txtNombre.Focus();

            if (tarjetaSeleccionada != null)
            {
                tarjetaSeleccionada.BackColor = colorBlanco;
                tarjetaSeleccionada = null;
            }

            ActualizarEstadoBotones();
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

        private Panel CrearTarjetaContacto(Contacto contacto)
        {
            Panel tarjeta = new Panel();

            tarjeta.Width = flpContactos.ClientSize.Width - 30;
            tarjeta.Height = 105;
            tarjeta.BackColor = colorBlanco;
            tarjeta.Margin = new Padding(5, 5, 10, 8);
            tarjeta.BorderStyle = BorderStyle.FixedSingle;
            tarjeta.Cursor = Cursors.Hand;
            tarjeta.Tag = contacto;

            Label lblNombreCompleto = new Label();
            lblNombreCompleto.Text = contacto.Nombre + " " + contacto.Apellido;
            lblNombreCompleto.Font = fuenteTarjetaTitulo;
            lblNombreCompleto.ForeColor = colorAzulOscuro;
            lblNombreCompleto.Location = new Point(12, 10);
            lblNombreCompleto.AutoSize = true;
            lblNombreCompleto.Tag = contacto;
            lblNombreCompleto.Cursor = Cursors.Hand;

            Label lblMovil = new Label();
            lblMovil.Text = "Móvil: " +
                (string.IsNullOrWhiteSpace(contacto.Movil) ? "No registrado" : contacto.Movil);
            lblMovil.Font = fuenteTarjetaDetalle;
            lblMovil.ForeColor = colorAzulGrisaceo;
            lblMovil.Location = new Point(12, 38);
            lblMovil.AutoSize = true;
            lblMovil.Tag = contacto;
            lblMovil.Cursor = Cursors.Hand;

            Label lblCorreo = new Label();
            lblCorreo.Text = "Correo: " +
    (string.IsNullOrWhiteSpace(contacto.Correo) ? "No registrado" : contacto.Correo);
            lblCorreo.Font = fuenteTarjetaDetalle;
            lblCorreo.ForeColor = colorAzulGrisaceo;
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

            ActualizarEstadoBotones();
            txtNombre.Focus();
        }

        private void ResaltarTarjeta(Panel tarjeta)
        {
            if (tarjetaSeleccionada != null)
            {
                tarjetaSeleccionada.BackColor = colorBlanco;
            }

            tarjetaSeleccionada = tarjeta;
            tarjetaSeleccionada.BackColor = colorGrisClaro;
        }

        private void MostrarTarjetasContactos(List<Contacto> contactos)
        {
            flpContactos.Controls.Clear();

            if (contactos.Count == 0)
            {
                Label lblSinResultados = new Label();

                lblSinResultados.Text = "No se encontraron contactos.";
                lblSinResultados.Font = fuenteLabel;
                lblSinResultados.ForeColor = colorAzulGrisaceo;
                lblSinResultados.AutoSize = true;
                lblSinResultados.Margin = new Padding(10, 10, 10, 10);

                flpContactos.Controls.Add(lblSinResultados);

                return;
            }

            foreach (Contacto contacto in contactos)
            {
                Panel tarjeta = CrearTarjetaContacto(contacto);
                flpContactos.Controls.Add(tarjeta);
            }
        }

        private void AplicarEstiloCampos()
        {
            TextBox[] cajasTexto =
            {
                txtNombre,
                txtApellido,
                txtDireccion,
                txtMovil,
                txtTelefono,
                txtCorreo,
                txtBuscar
            };

            foreach (TextBox cajaTexto in cajasTexto)
            {
                cajaTexto.Font = fuenteCampo;
                cajaTexto.ForeColor = colorAzulOscuro;
                cajaTexto.BackColor = colorBlanco;
                cajaTexto.BorderStyle = BorderStyle.FixedSingle;
                cajaTexto.Margin = new Padding(5, 5, 10, 5);
            }

            ComboBox[] combos =
            {
                cmbGenero,
                cmbEstadoCivil
            };

            foreach (ComboBox combo in combos)
            {
                combo.Font = fuenteCampo;
                combo.ForeColor = colorAzulOscuro;
                combo.BackColor = colorBlanco;
                combo.DropDownStyle = ComboBoxStyle.DropDownList;
                combo.Margin = new Padding(5, 5, 10, 5);
            }

            dtpFechaNacimiento.Font = fuenteCampo;
            dtpFechaNacimiento.CalendarForeColor = colorAzulOscuro;
            dtpFechaNacimiento.CalendarMonthBackground = colorBlanco;
            dtpFechaNacimiento.Margin = new Padding(5, 5, 10, 5);
        }

        private void AplicarEstiloBotonPrincipal(Button boton)
        {
            boton.Font = fuenteBoton;
            boton.BackColor = colorAzulGrisaceo;
            boton.ForeColor = colorBlanco;
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.Cursor = Cursors.Hand;
            boton.Height = 38;
        }

        private void AplicarEstiloBotonSecundario(Button boton)
        {
            boton.Font = fuenteBoton;
            boton.BackColor = colorGrisClaro;
            boton.ForeColor = colorAzulGrisaceo;
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.Cursor = Cursors.Hand;
            boton.Height = 38;
        }

        private void AplicarEstiloBotones()
        {
            AplicarEstiloBotonPrincipal(btnGuardar);

            AplicarEstiloBotonSecundario(btnBuscar);
            AplicarEstiloBotonSecundario(btnLimpiar);
            AplicarEstiloBotonSecundario(btnNuevo);
            AplicarEstiloBotonSecundario(btnModificar);
            AplicarEstiloBotonSecundario(btnEliminar);
        }

        private void AplicarEstilosGenerales()
        {
            this.BackColor = colorFondoClaro;
            this.Font = fuenteCampo;

            tlpPrincipal.BackColor = colorFondoClaro;
            pnlEncabezado.BackColor = colorFondoClaro;
            gbBusqueda.BackColor = colorFondoClaro;
            tlpContenido.BackColor = colorFondoClaro;
            gbDatosContacto.BackColor = colorFondoClaro;
            gbListadoContactos.BackColor = colorFondoClaro;
            flpBotones.BackColor = colorFondoClaro;
            flpContactos.BackColor = colorFondoClaro;
        }

        private void AplicarEstiloEncabezado()
        {
            lblTitulo.ForeColor = colorAzulOscuro;
            lblTitulo.Font = fuenteTitulo;
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblTitulo.Dock = DockStyle.Fill;

            pnlEncabezado.BackColor = colorFondoClaro;
        }

        private void AplicarEstiloGroupBox()
        {
            gbBusqueda.ForeColor = colorAzulOscuro;
            gbBusqueda.Font = fuenteLabel;
            gbBusqueda.BackColor = colorFondoClaro;

            gbDatosContacto.ForeColor = colorAzulOscuro;
            gbDatosContacto.Font = fuenteLabel;
            gbDatosContacto.BackColor = colorFondoClaro;

            gbListadoContactos.ForeColor = colorAzulOscuro;
            gbListadoContactos.Font = fuenteLabel;
            gbListadoContactos.BackColor = colorFondoClaro;
        }

        private void ActualizarEstadoBotones()
        {
            bool hayContactoSeleccionado = idContactoSeleccionado != 0;

            btnModificar.Enabled = hayContactoSeleccionado;
            btnEliminar.Enabled = hayContactoSeleccionado;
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
                txtBuscar.Focus();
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
            txtBuscar.Focus();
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

        private void flpContactos_SizeChanged(object sender, EventArgs e)
        {
            foreach (Control control in flpContactos.Controls)
            {
                control.Width = flpContactos.ClientSize.Width - 30;
            }
        }
    }
}

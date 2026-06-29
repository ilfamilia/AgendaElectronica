namespace AgendaElectronica
{
    partial class frmAgenda
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tlpPrincipal = new System.Windows.Forms.TableLayoutPanel();
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.gbBusqueda = new System.Windows.Forms.GroupBox();
            this.flpBusqueda = new System.Windows.Forms.FlowLayoutPanel();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.tlpContenido = new System.Windows.Forms.TableLayoutPanel();
            this.gbDatosContacto = new System.Windows.Forms.GroupBox();
            this.tlpDatosContacto = new System.Windows.Forms.TableLayoutPanel();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblApellido = new System.Windows.Forms.Label();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.lblFechaNacimiento = new System.Windows.Forms.Label();
            this.dtpFechaNacimiento = new System.Windows.Forms.DateTimePicker();
            this.lblDireccion = new System.Windows.Forms.Label();
            this.txtDireccion = new System.Windows.Forms.TextBox();
            this.lblGenero = new System.Windows.Forms.Label();
            this.cmbGenero = new System.Windows.Forms.ComboBox();
            this.lblEstadoCivil = new System.Windows.Forms.Label();
            this.cmbEstadoCivil = new System.Windows.Forms.ComboBox();
            this.lblMovil = new System.Windows.Forms.Label();
            this.txtMovil = new System.Windows.Forms.TextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.lblCorreo = new System.Windows.Forms.Label();
            this.txtCorreo = new System.Windows.Forms.TextBox();
            this.gbListadoContactos = new System.Windows.Forms.GroupBox();
            this.flpContactos = new System.Windows.Forms.FlowLayoutPanel();
            this.flpBotones = new System.Windows.Forms.FlowLayoutPanel();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.tlpPrincipal.SuspendLayout();
            this.pnlEncabezado.SuspendLayout();
            this.gbBusqueda.SuspendLayout();
            this.flpBusqueda.SuspendLayout();
            this.tlpContenido.SuspendLayout();
            this.gbDatosContacto.SuspendLayout();
            this.tlpDatosContacto.SuspendLayout();
            this.gbListadoContactos.SuspendLayout();
            this.flpBotones.SuspendLayout();
            this.SuspendLayout();
            // 
            // tlpPrincipal
            // 
            this.tlpPrincipal.ColumnCount = 1;
            this.tlpPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.Controls.Add(this.pnlEncabezado, 0, 0);
            this.tlpPrincipal.Controls.Add(this.gbBusqueda, 0, 1);
            this.tlpPrincipal.Controls.Add(this.tlpContenido, 0, 2);
            this.tlpPrincipal.Controls.Add(this.flpBotones, 0, 3);
            this.tlpPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpPrincipal.Location = new System.Drawing.Point(0, 0);
            this.tlpPrincipal.Name = "tlpPrincipal";
            this.tlpPrincipal.RowCount = 4;
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tlpPrincipal.Size = new System.Drawing.Size(1064, 657);
            this.tlpPrincipal.TabIndex = 0;
            // 
            // pnlEncabezado
            // 
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEncabezado.Location = new System.Drawing.Point(3, 3);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(1058, 54);
            this.pnlEncabezado.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ImageAlign = System.Drawing.ContentAlignment.TopLeft;
            this.lblTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(1058, 54);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Agenda Electrónica";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbBusqueda
            // 
            this.gbBusqueda.Controls.Add(this.flpBusqueda);
            this.gbBusqueda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbBusqueda.Location = new System.Drawing.Point(3, 63);
            this.gbBusqueda.Name = "gbBusqueda";
            this.gbBusqueda.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.gbBusqueda.Size = new System.Drawing.Size(1058, 89);
            this.gbBusqueda.TabIndex = 1;
            this.gbBusqueda.TabStop = false;
            this.gbBusqueda.Text = "Buscar contacto";
            // 
            // flpBusqueda
            // 
            this.flpBusqueda.Controls.Add(this.lblBuscar);
            this.flpBusqueda.Controls.Add(this.txtBuscar);
            this.flpBusqueda.Controls.Add(this.btnBuscar);
            this.flpBusqueda.Controls.Add(this.btnLimpiar);
            this.flpBusqueda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpBusqueda.Location = new System.Drawing.Point(10, 45);
            this.flpBusqueda.Name = "flpBusqueda";
            this.flpBusqueda.Padding = new System.Windows.Forms.Padding(10);
            this.flpBusqueda.Size = new System.Drawing.Size(1038, 36);
            this.flpBusqueda.TabIndex = 0;
            this.flpBusqueda.WrapContents = false;
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(13, 10);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(126, 37);
            this.lblBuscar.TabIndex = 0;
            this.lblBuscar.Text = "Buscar:";
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(145, 13);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(300, 44);
            this.txtBuscar.TabIndex = 1;
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(451, 13);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(100, 23);
            this.btnBuscar.TabIndex = 2;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.Location = new System.Drawing.Point(557, 13);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(100, 23);
            this.btnLimpiar.TabIndex = 3;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // tlpContenido
            // 
            this.tlpContenido.ColumnCount = 2;
            this.tlpContenido.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 420F));
            this.tlpContenido.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpContenido.Controls.Add(this.gbDatosContacto, 0, 0);
            this.tlpContenido.Controls.Add(this.gbListadoContactos, 1, 0);
            this.tlpContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpContenido.Location = new System.Drawing.Point(3, 158);
            this.tlpContenido.Name = "tlpContenido";
            this.tlpContenido.RowCount = 1;
            this.tlpContenido.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpContenido.Size = new System.Drawing.Size(1058, 426);
            this.tlpContenido.TabIndex = 2;
            // 
            // gbDatosContacto
            // 
            this.gbDatosContacto.Controls.Add(this.tlpDatosContacto);
            this.gbDatosContacto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbDatosContacto.Location = new System.Drawing.Point(3, 3);
            this.gbDatosContacto.Name = "gbDatosContacto";
            this.gbDatosContacto.Padding = new System.Windows.Forms.Padding(12, 5, 12, 12);
            this.gbDatosContacto.Size = new System.Drawing.Size(414, 420);
            this.gbDatosContacto.TabIndex = 0;
            this.gbDatosContacto.TabStop = false;
            this.gbDatosContacto.Text = "Datos del contacto";
            // 
            // tlpDatosContacto
            // 
            this.tlpDatosContacto.ColumnCount = 2;
            this.tlpDatosContacto.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tlpDatosContacto.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDatosContacto.Controls.Add(this.lblNombre, 0, 0);
            this.tlpDatosContacto.Controls.Add(this.txtNombre, 1, 0);
            this.tlpDatosContacto.Controls.Add(this.lblApellido, 0, 1);
            this.tlpDatosContacto.Controls.Add(this.txtApellido, 1, 1);
            this.tlpDatosContacto.Controls.Add(this.lblFechaNacimiento, 0, 2);
            this.tlpDatosContacto.Controls.Add(this.dtpFechaNacimiento, 1, 2);
            this.tlpDatosContacto.Controls.Add(this.lblDireccion, 0, 3);
            this.tlpDatosContacto.Controls.Add(this.txtDireccion, 1, 3);
            this.tlpDatosContacto.Controls.Add(this.lblGenero, 0, 4);
            this.tlpDatosContacto.Controls.Add(this.cmbGenero, 1, 4);
            this.tlpDatosContacto.Controls.Add(this.lblEstadoCivil, 0, 5);
            this.tlpDatosContacto.Controls.Add(this.cmbEstadoCivil, 1, 5);
            this.tlpDatosContacto.Controls.Add(this.lblMovil, 0, 6);
            this.tlpDatosContacto.Controls.Add(this.txtMovil, 1, 6);
            this.tlpDatosContacto.Controls.Add(this.lblTelefono, 0, 7);
            this.tlpDatosContacto.Controls.Add(this.txtTelefono, 1, 7);
            this.tlpDatosContacto.Controls.Add(this.lblCorreo, 0, 8);
            this.tlpDatosContacto.Controls.Add(this.txtCorreo, 1, 8);
            this.tlpDatosContacto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpDatosContacto.Location = new System.Drawing.Point(12, 42);
            this.tlpDatosContacto.Name = "tlpDatosContacto";
            this.tlpDatosContacto.Padding = new System.Windows.Forms.Padding(15, 10, 15, 15);
            this.tlpDatosContacto.RowCount = 10;
            this.tlpDatosContacto.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpDatosContacto.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpDatosContacto.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpDatosContacto.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpDatosContacto.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpDatosContacto.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpDatosContacto.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpDatosContacto.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpDatosContacto.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.tlpDatosContacto.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpDatosContacto.Size = new System.Drawing.Size(390, 366);
            this.tlpDatosContacto.TabIndex = 0;
            // 
            // lblNombre
            // 
            this.lblNombre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNombre.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblNombre.Location = new System.Drawing.Point(20, 14);
            this.lblNombre.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(140, 34);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre:";
            this.lblNombre.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtNombre
            // 
            this.txtNombre.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNombre.Location = new System.Drawing.Point(170, 16);
            this.txtNombre.Margin = new System.Windows.Forms.Padding(5, 6, 10, 6);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(195, 44);
            this.txtNombre.TabIndex = 1;
            // 
            // lblApellido
            // 
            this.lblApellido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblApellido.Location = new System.Drawing.Point(20, 56);
            this.lblApellido.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.lblApellido.Name = "lblApellido";
            this.lblApellido.Size = new System.Drawing.Size(140, 34);
            this.lblApellido.TabIndex = 2;
            this.lblApellido.Text = "Apellido:";
            this.lblApellido.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtApellido
            // 
            this.txtApellido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtApellido.Location = new System.Drawing.Point(170, 58);
            this.txtApellido.Margin = new System.Windows.Forms.Padding(5, 6, 10, 6);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(195, 44);
            this.txtApellido.TabIndex = 3;
            // 
            // lblFechaNacimiento
            // 
            this.lblFechaNacimiento.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFechaNacimiento.Location = new System.Drawing.Point(20, 98);
            this.lblFechaNacimiento.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.lblFechaNacimiento.Name = "lblFechaNacimiento";
            this.lblFechaNacimiento.Size = new System.Drawing.Size(140, 34);
            this.lblFechaNacimiento.TabIndex = 4;
            this.lblFechaNacimiento.Text = "Fecha nacimiento:";
            this.lblFechaNacimiento.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpFechaNacimiento
            // 
            this.dtpFechaNacimiento.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dtpFechaNacimiento.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaNacimiento.Location = new System.Drawing.Point(170, 100);
            this.dtpFechaNacimiento.Margin = new System.Windows.Forms.Padding(5, 6, 10, 6);
            this.dtpFechaNacimiento.Name = "dtpFechaNacimiento";
            this.dtpFechaNacimiento.Size = new System.Drawing.Size(195, 44);
            this.dtpFechaNacimiento.TabIndex = 5;
            // 
            // lblDireccion
            // 
            this.lblDireccion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDireccion.Location = new System.Drawing.Point(20, 140);
            this.lblDireccion.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.Size = new System.Drawing.Size(140, 34);
            this.lblDireccion.TabIndex = 6;
            this.lblDireccion.Text = "Dirección:";
            this.lblDireccion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtDireccion
            // 
            this.txtDireccion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDireccion.Location = new System.Drawing.Point(170, 142);
            this.txtDireccion.Margin = new System.Windows.Forms.Padding(5, 6, 10, 6);
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.Size = new System.Drawing.Size(195, 44);
            this.txtDireccion.TabIndex = 7;
            // 
            // lblGenero
            // 
            this.lblGenero.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblGenero.Location = new System.Drawing.Point(20, 182);
            this.lblGenero.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.lblGenero.Name = "lblGenero";
            this.lblGenero.Size = new System.Drawing.Size(140, 34);
            this.lblGenero.TabIndex = 8;
            this.lblGenero.Text = "Género:";
            this.lblGenero.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbGenero
            // 
            this.cmbGenero.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbGenero.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGenero.FormattingEnabled = true;
            this.cmbGenero.Location = new System.Drawing.Point(170, 184);
            this.cmbGenero.Margin = new System.Windows.Forms.Padding(5, 6, 10, 6);
            this.cmbGenero.Name = "cmbGenero";
            this.cmbGenero.Size = new System.Drawing.Size(195, 45);
            this.cmbGenero.TabIndex = 9;
            // 
            // lblEstadoCivil
            // 
            this.lblEstadoCivil.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEstadoCivil.Location = new System.Drawing.Point(20, 224);
            this.lblEstadoCivil.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.lblEstadoCivil.Name = "lblEstadoCivil";
            this.lblEstadoCivil.Size = new System.Drawing.Size(140, 34);
            this.lblEstadoCivil.TabIndex = 10;
            this.lblEstadoCivil.Text = "Estado civil:";
            this.lblEstadoCivil.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbEstadoCivil
            // 
            this.cmbEstadoCivil.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cmbEstadoCivil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEstadoCivil.FormattingEnabled = true;
            this.cmbEstadoCivil.Location = new System.Drawing.Point(170, 226);
            this.cmbEstadoCivil.Margin = new System.Windows.Forms.Padding(5, 6, 10, 6);
            this.cmbEstadoCivil.Name = "cmbEstadoCivil";
            this.cmbEstadoCivil.Size = new System.Drawing.Size(195, 45);
            this.cmbEstadoCivil.TabIndex = 11;
            // 
            // lblMovil
            // 
            this.lblMovil.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMovil.Location = new System.Drawing.Point(20, 266);
            this.lblMovil.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.lblMovil.Name = "lblMovil";
            this.lblMovil.Size = new System.Drawing.Size(140, 34);
            this.lblMovil.TabIndex = 12;
            this.lblMovil.Text = "Móvil:";
            this.lblMovil.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtMovil
            // 
            this.txtMovil.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMovil.Location = new System.Drawing.Point(170, 268);
            this.txtMovil.Margin = new System.Windows.Forms.Padding(5, 6, 10, 6);
            this.txtMovil.Name = "txtMovil";
            this.txtMovil.Size = new System.Drawing.Size(195, 44);
            this.txtMovil.TabIndex = 13;
            // 
            // lblTelefono
            // 
            this.lblTelefono.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTelefono.Location = new System.Drawing.Point(20, 308);
            this.lblTelefono.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(140, 34);
            this.lblTelefono.TabIndex = 14;
            this.lblTelefono.Text = "Teléfono:";
            this.lblTelefono.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtTelefono.Location = new System.Drawing.Point(170, 310);
            this.txtTelefono.Margin = new System.Windows.Forms.Padding(5, 6, 10, 6);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(195, 44);
            this.txtTelefono.TabIndex = 15;
            // 
            // lblCorreo
            // 
            this.lblCorreo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCorreo.Location = new System.Drawing.Point(20, 350);
            this.lblCorreo.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.lblCorreo.Name = "lblCorreo";
            this.lblCorreo.Size = new System.Drawing.Size(140, 34);
            this.lblCorreo.TabIndex = 16;
            this.lblCorreo.Text = "Correo:";
            this.lblCorreo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtCorreo
            // 
            this.txtCorreo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCorreo.Location = new System.Drawing.Point(170, 352);
            this.txtCorreo.Margin = new System.Windows.Forms.Padding(5, 6, 10, 6);
            this.txtCorreo.Name = "txtCorreo";
            this.txtCorreo.Size = new System.Drawing.Size(195, 44);
            this.txtCorreo.TabIndex = 17;
            // 
            // gbListadoContactos
            // 
            this.gbListadoContactos.Controls.Add(this.flpContactos);
            this.gbListadoContactos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbListadoContactos.Location = new System.Drawing.Point(423, 3);
            this.gbListadoContactos.Name = "gbListadoContactos";
            this.gbListadoContactos.Padding = new System.Windows.Forms.Padding(12, 15, 12, 12);
            this.gbListadoContactos.Size = new System.Drawing.Size(632, 420);
            this.gbListadoContactos.TabIndex = 1;
            this.gbListadoContactos.TabStop = false;
            this.gbListadoContactos.Text = "Listado de contactos";
            // 
            // flpContactos
            // 
            this.flpContactos.AutoScroll = true;
            this.flpContactos.BackColor = System.Drawing.Color.White;
            this.flpContactos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpContactos.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpContactos.Location = new System.Drawing.Point(12, 52);
            this.flpContactos.Name = "flpContactos";
            this.flpContactos.Padding = new System.Windows.Forms.Padding(6, 12, 12, 12);
            this.flpContactos.Size = new System.Drawing.Size(608, 356);
            this.flpContactos.TabIndex = 1;
            this.flpContactos.WrapContents = false;
            this.flpContactos.SizeChanged += new System.EventHandler(this.flpContactos_SizeChanged);
            // 
            // flpBotones
            // 
            this.flpBotones.Controls.Add(this.btnEliminar);
            this.flpBotones.Controls.Add(this.btnModificar);
            this.flpBotones.Controls.Add(this.btnGuardar);
            this.flpBotones.Controls.Add(this.btnNuevo);
            this.flpBotones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpBotones.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpBotones.Location = new System.Drawing.Point(3, 590);
            this.flpBotones.Name = "flpBotones";
            this.flpBotones.Padding = new System.Windows.Forms.Padding(15);
            this.flpBotones.Size = new System.Drawing.Size(1058, 64);
            this.flpBotones.TabIndex = 3;
            this.flpBotones.WrapContents = false;
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(915, 18);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(110, 23);
            this.btnEliminar.TabIndex = 0;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.Location = new System.Drawing.Point(799, 18);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(110, 23);
            this.btnModificar.TabIndex = 1;
            this.btnModificar.Text = "Modificar";
            this.btnModificar.UseVisualStyleBackColor = true;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(683, 18);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(110, 23);
            this.btnGuardar.TabIndex = 2;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnNuevo
            // 
            this.btnNuevo.Location = new System.Drawing.Point(567, 18);
            this.btnNuevo.Name = "btnNuevo";
            this.btnNuevo.Size = new System.Drawing.Size(110, 23);
            this.btnNuevo.TabIndex = 3;
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.UseVisualStyleBackColor = true;
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // frmAgenda
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1064, 657);
            this.Controls.Add(this.tlpPrincipal);
            this.MinimumSize = new System.Drawing.Size(1100, 760);
            this.Name = "frmAgenda";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Agenda Electrónica";
            this.tlpPrincipal.ResumeLayout(false);
            this.pnlEncabezado.ResumeLayout(false);
            this.gbBusqueda.ResumeLayout(false);
            this.flpBusqueda.ResumeLayout(false);
            this.flpBusqueda.PerformLayout();
            this.tlpContenido.ResumeLayout(false);
            this.gbDatosContacto.ResumeLayout(false);
            this.tlpDatosContacto.ResumeLayout(false);
            this.tlpDatosContacto.PerformLayout();
            this.gbListadoContactos.ResumeLayout(false);
            this.flpBotones.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpPrincipal;
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox gbBusqueda;
        private System.Windows.Forms.FlowLayoutPanel flpBusqueda;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.TableLayoutPanel tlpContenido;
        private System.Windows.Forms.GroupBox gbDatosContacto;
        private System.Windows.Forms.TableLayoutPanel tlpDatosContacto;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.Label lblFechaNacimiento;
        private System.Windows.Forms.DateTimePicker dtpFechaNacimiento;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.Label lblGenero;
        private System.Windows.Forms.ComboBox cmbGenero;
        private System.Windows.Forms.Label lblEstadoCivil;
        private System.Windows.Forms.ComboBox cmbEstadoCivil;
        private System.Windows.Forms.Label lblMovil;
        private System.Windows.Forms.TextBox txtMovil;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblCorreo;
        private System.Windows.Forms.TextBox txtCorreo;
        private System.Windows.Forms.GroupBox gbListadoContactos;
        private System.Windows.Forms.FlowLayoutPanel flpBotones;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnModificar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.FlowLayoutPanel flpContactos;
    }
}


namespace LavacarSystem.Presentacion
{
    partial class frmMenuPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMenuPrincipal));
            picLogo = new PictureBox();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            btnClientes = new Button();
            btnVehiculos = new Button();
            btnServicios = new Button();
            btnOrdenes = new Button();
            btnSalir = new Button();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(149, 27);
            picLogo.Margin = new Padding(3, 4, 3, 4);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(229, 267);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitulo.Location = new Point(23, 307);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(480, 60);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "LavacarSystem";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.Font = new Font("Segoe UI", 10F);
            lblSubtitulo.Location = new Point(23, 367);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(480, 33);
            lblSubtitulo.TabIndex = 2;
            lblSubtitulo.Text = "Sistema de gestión - Detailing Ayala";
            lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnClientes
            // 
            btnClientes.Location = new Point(91, 427);
            btnClientes.Margin = new Padding(3, 4, 3, 4);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(343, 60);
            btnClientes.TabIndex = 1;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = true;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnVehiculos
            // 
            btnVehiculos.Location = new Point(91, 500);
            btnVehiculos.Margin = new Padding(3, 4, 3, 4);
            btnVehiculos.Name = "btnVehiculos";
            btnVehiculos.Size = new Size(343, 60);
            btnVehiculos.TabIndex = 2;
            btnVehiculos.Text = "Vehículos";
            btnVehiculos.UseVisualStyleBackColor = true;
            btnVehiculos.Click += btnVehiculos_Click;
            // 
            // btnServicios
            // 
            btnServicios.Location = new Point(91, 573);
            btnServicios.Margin = new Padding(3, 4, 3, 4);
            btnServicios.Name = "btnServicios";
            btnServicios.Size = new Size(343, 60);
            btnServicios.TabIndex = 3;
            btnServicios.Text = "Servicios";
            btnServicios.UseVisualStyleBackColor = true;
            btnServicios.Click += btnServicios_Click;
            // 
            // btnOrdenes
            // 
            btnOrdenes.Location = new Point(91, 647);
            btnOrdenes.Margin = new Padding(3, 4, 3, 4);
            btnOrdenes.Name = "btnOrdenes";
            btnOrdenes.Size = new Size(343, 60);
            btnOrdenes.TabIndex = 4;
            btnOrdenes.Text = "Órdenes";
            btnOrdenes.UseVisualStyleBackColor = true;
            btnOrdenes.Click += btnOrdenes_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(91, 733);
            btnSalir.Margin = new Padding(3, 4, 3, 4);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(343, 60);
            btnSalir.TabIndex = 5;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // frmMenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(526, 827);
            Controls.Add(picLogo);
            Controls.Add(lblTitulo);
            Controls.Add(lblSubtitulo);
            Controls.Add(btnClientes);
            Controls.Add(btnVehiculos);
            Controls.Add(btnServicios);
            Controls.Add(btnOrdenes);
            Controls.Add(btnSalir);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "frmMenuPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LavacarSystem - Menú principal";
            Load += frmMenuPrincipal_Load;
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox picLogo;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Button btnClientes;
        private Button btnVehiculos;
        private Button btnServicios;
        private Button btnOrdenes;
        private Button btnSalir;
    }
}
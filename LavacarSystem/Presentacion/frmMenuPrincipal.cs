using LavacarSystem.Datos;

namespace LavacarSystem.Presentacion
{
    public partial class frmMenuPrincipal : Form
    {
        public frmMenuPrincipal()
        {
            InitializeComponent();
            Estilos.AplicarEstilo(this);
            CargarLogo();
        }

        private void frmMenuPrincipal_Load(object sender, EventArgs e)
        {
            if (!ConexionBD.ProbarConexion())
            {
                MessageBox.Show(
                    "No se pudo conectar con la base de datos.\nVerifique que SQL Server esté encendido.",
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void CargarLogo()
        {
            string rutaLogo = Path.Combine(AppContext.BaseDirectory, "Recursos", "logo.jpg");

            if (File.Exists(rutaLogo))
                picLogo.Image = Image.FromFile(rutaLogo);
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            using (frmClientes formulario = new frmClientes())
            {
                formulario.ShowDialog();
            }
        }

        private void btnVehiculos_Click(object sender, EventArgs e)
        {
            using (frmVehiculos formulario = new frmVehiculos())
            {
                formulario.ShowDialog();
            }
        }

        private void btnServicios_Click(object sender, EventArgs e)
        {
            using (frmServicios formulario = new frmServicios())
            {
                formulario.ShowDialog();
            }
        }

        private void btnOrdenes_Click(object sender, EventArgs e)
        {
            using (frmOrdenes formulario = new frmOrdenes())
            {
                formulario.ShowDialog();
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
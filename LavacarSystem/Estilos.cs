namespace LavacarSystem.Presentacion
{
    public static class Estilos
    {
        private static readonly Color ColorFondo = Color.Black;
        private static readonly Color ColorPanel = Color.FromArgb(30, 30, 30);
        private static readonly Color ColorFilaAlterna = Color.FromArgb(45, 45, 45);
        private static readonly Color ColorRojo = Color.FromArgb(200, 16, 46);
        private static readonly Color ColorRojoClaro = Color.FromArgb(230, 40, 60);
        private static readonly Color ColorGris = Color.FromArgb(55, 55, 55);
        private static readonly Color ColorGrisClaro = Color.FromArgb(75, 75, 75);
        private static readonly Color ColorTexto = Color.White;
        private static readonly Color ColorTextoSecundario = Color.FromArgb(200, 200, 200);

        public static void AplicarEstilo(Form formulario)
        {
            formulario.BackColor = ColorFondo;
            formulario.ForeColor = ColorTexto;

            foreach (Control control in formulario.Controls)
            {
                if (control is Button boton)
                    EstilizarBoton(boton);
                else if (control is TextBox cajaTexto)
                    EstilizarCajaTexto(cajaTexto);
                else if (control is ComboBox lista)
                    EstilizarLista(lista);
                else if (control is DataGridView tabla)
                    EstilizarTabla(tabla);
                else if (control is Label etiqueta)
                    EstilizarEtiqueta(etiqueta);
            }
        }

        private static void EstilizarBoton(Button boton)
        {
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.ForeColor = ColorTexto;
            boton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            boton.Cursor = Cursors.Hand;

            if (boton.Name == "btnSalir" || boton.Name == "btnLimpiar")
            {
                boton.BackColor = ColorGris;
                boton.FlatAppearance.MouseOverBackColor = ColorGrisClaro;
            }
            else
            {
                boton.BackColor = ColorRojo;
                boton.FlatAppearance.MouseOverBackColor = ColorRojoClaro;
            }
        }

        private static void EstilizarCajaTexto(TextBox cajaTexto)
        {
            cajaTexto.BackColor = ColorPanel;
            cajaTexto.ForeColor = ColorTexto;
            cajaTexto.BorderStyle = BorderStyle.FixedSingle;
        }

        private static void EstilizarLista(ComboBox lista)
        {
            lista.FlatStyle = FlatStyle.Flat;
            lista.BackColor = ColorPanel;
            lista.ForeColor = ColorTexto;
        }

        private static void EstilizarEtiqueta(Label etiqueta)
        {
            if (etiqueta.Name == "lblSubtitulo" || etiqueta.Name == "lblCantidad")
                etiqueta.ForeColor = ColorTextoSecundario;
            else
                etiqueta.ForeColor = ColorTexto;
        }

        private static void EstilizarTabla(DataGridView tabla)
        {
            tabla.BackgroundColor = ColorPanel;
            tabla.BorderStyle = BorderStyle.None;
            tabla.GridColor = ColorGris;
            tabla.EnableHeadersVisualStyles = false;

            tabla.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            tabla.ColumnHeadersHeight = 32;
            tabla.ColumnHeadersDefaultCellStyle.BackColor = ColorRojo;
            tabla.ColumnHeadersDefaultCellStyle.ForeColor = ColorTexto;
            tabla.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorRojo;
            tabla.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);

            tabla.DefaultCellStyle.BackColor = ColorPanel;
            tabla.DefaultCellStyle.ForeColor = ColorTexto;
            tabla.DefaultCellStyle.SelectionBackColor = ColorRojo;
            tabla.DefaultCellStyle.SelectionForeColor = ColorTexto;
            tabla.AlternatingRowsDefaultCellStyle.BackColor = ColorFilaAlterna;
            tabla.RowTemplate.Height = 28;
        }
    }
}
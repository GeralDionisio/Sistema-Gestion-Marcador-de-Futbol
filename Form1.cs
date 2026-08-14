namespace Sistema_Gestion_Marcador_de_Futbol
{
    public partial class Form1 : Form
    {

        private int GolesLocales = 0;
        private int GolesVisitante = 0;
        private int TotalEventos = 0;
        private int Minutos = 0;
        private bool PartidoEnCurso = false;

        public Form1()
        {
            InitializeComponent();

        }

        private void btnGolLocal_Click(object sender, EventArgs e)
        {
            if (!PartidoEnCurso)
            {
                GolesLocales++;
                lblGolesLocal.Text = GolesLocales.ToString();

                TotalEventos++;
                lblEventos.Text = GolesLocales.ToString();
                lblUltimoEvento.Text = $"GOOOOOL DE {txtEquipoLocal.Text}, EN EL MINUTO: {txtMinuto.Text}";

            }


        }

        private void btnGolVisitante_Click(object sender, EventArgs e)
        {
            if (!PartidoEnCurso)
            {
                GolesVisitante++;
                lblGolVisitante.Text = GolesVisitante.ToString();

                TotalEventos++;
                lblEventos.Text = GolesVisitante.ToString();
                lblUltimoEvento.Text = $"GOOOOOOL DE {txtEquipoVisitante.Text}, EN EL MINUTO: {txtMinuto.Text}";




            }
        }

        private void btnTarjetaAmarilla_Click(object sender, EventArgs e)
        {
            if (!PartidoEnCurso)
            {
                TotalEventos++;
                lblEventos.Text = TotalEventos.ToString();
                lblUltimoEvento.Text = $"Tarjeta Amarilla sacada en el minuto: {txtMinuto.Text}";
            }
        }

        private void btnTarjetaRoja_Click(object sender, EventArgs e)
        {
            if (!PartidoEnCurso)
            {
                TotalEventos++;
                lblEventos.Text = TotalEventos.ToString();
                lblUltimoEvento.Text = $"Tarjeta Roja sacada en el minuto: {txtMinuto.Text}";
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Minutos++;
            txtMinuto.Text = txtMinuto.ToString();
            txtMinuto.Text = Minutos.ToString();
        }

        private void tlsNuevo_Click(object sender, EventArgs e)
        {
            GolesLocales = 0;
            GolesVisitante = 0;
            TotalEventos = 0;
            txtMinuto.Clear();
            txtEstadio.Clear();
            txtEquipoVisitante.Clear();
            txtEquipoLocal.Clear();
            txtArbitro.Clear();
            lblUltimoEvento.Text = "Reinicio del partido";
            lblGolVisitante.Text = "0";
            lblGolesLocal.Text = "0";
            lblEventos.Text = "0";
            lblPartido.Text = "PARTIDO REINICIADO";
            lblPartido.BackColor = Color.Red;


        }

        private void btnReiniciarMarcador_Click(object sender, EventArgs e)
        {
            GolesLocales = 0;
            GolesVisitante = 0;
            TotalEventos = 0;
            txtMinuto.Clear();
            txtEstadio.Clear();
            txtEquipoVisitante.Clear();
            txtEquipoLocal.Clear();
            txtArbitro.Clear();
            lblUltimoEvento.Text = "Reinicio del partido";
            lblGolVisitante.Text = "0";
            lblGolesLocal.Text = "0";
            lblEventos.Text = "0";
            lblPartido.Text = "PARTIDO REINICIADO";
            lblPartido.BackColor = Color.Red;


        }

        private void tlsGolLocal_Click(object sender, EventArgs e)
        {
            if (!PartidoEnCurso)
            {
                GolesLocales++;
                lblGolesLocal.Text = GolesLocales.ToString();

                TotalEventos++;
                lblEventos.Text = GolesVisitante.ToString();
                lblUltimoEvento.Text = $"GOOOOOL DE {txtEquipoLocal.Text},Minuto: {Minutos}";

            }
        }

        private void tlsGolVisitante_Click(object sender, EventArgs e)
        {
            if (!PartidoEnCurso)
            {
                GolesVisitante++;
                lblGolVisitante.Text = GolesVisitante.ToString();

                TotalEventos++;
                lblEventos.Text = GolesVisitante.ToString();
                lblUltimoEvento.Text = $"GOOOOOOL DE {txtEquipoVisitante.Text},Minuto: {Minutos}";



            }
        }

        private void tlsSalir_Click(object sender, EventArgs e)
        {
            DialogResult resultado = MessageBox.Show("¿Estas seguro de cerrar el sistema",
                 "Confirmar Salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void tlsFinalizar_Click(object sender, EventArgs e)
        {

            timer1.Stop();

            PartidoEnCurso = false;


            lblEstado.Text = "PARTIDO FINALIZADO";
            lblUltimoEvento.Text = $"Fin del partido en el minuto {txtMinuto.Text}'";
            lblPartido.Text = $"Partido Finalizado";
            lblPartido.BackColor = Color.Red;

            string local = string.IsNullOrWhiteSpace(txtEquipoLocal.Text) ? "Local" : txtEquipoLocal.Text;
            string visitante = string.IsNullOrWhiteSpace(txtEquipoVisitante.Text) ? "Visitante" : txtEquipoVisitante.Text;

            MessageBox.Show(
                $"El partido ha finalizado.\n\n" +
                $"Resultado Final:\n" +
                $"{local} {GolesLocales} - {GolesVisitante} {visitante}\n\n" +
                $"Tiempo jugado: {txtMinuto.Text} minutos.",
                "Partido Finalizado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information

            );
        }

        private void tlsIniciar_Click(object sender, EventArgs e)
        {
            lblPartido.Text = "PARTIDO EN CURSO";
            lblPartido.BackColor = Color.LightGreen;
        }

        private void tlsGuardar_Click(object sender, EventArgs e)
        {

            saveFileDialog1.Filter = "Archivo de texto (.txt)|.txt";
            saveFileDialog1.Title = "Guardar Resumen del Partido";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string reporte = $@"=== RESUMEN DEL PARTIDO ===
                 Equipo Local: {txtEquipoLocal.Text} ({GolesLocales})
                 Equipo Visitante: {txtEquipoVisitante.Text} ({GolesVisitante})
                 Árbitro: {txtArbitro.Text}
                 Estadio: {txtEstadio.Text}
                 Minutos jugados: {txtMinuto.Text}
                 Total de eventos: {TotalEventos}";

                System.IO.File.WriteAllText(saveFileDialog1.FileName, reporte);
                MessageBox.Show("¡Partido guardado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void lblMinutos_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void mnuNuevoPartido_Click(object sender, EventArgs e)
        {
            GolesLocales = 0;
            GolesVisitante = 0;
            TotalEventos = 0;
            txtMinuto.Clear();
            txtEstadio.Clear();
            txtEquipoVisitante.Clear();
            txtEquipoLocal.Clear();
            txtArbitro.Clear();
            lblUltimoEvento.Text = "Reinicio del partido";
            lblGolVisitante.Text = "0";
            lblGolesLocal.Text = "0";
            lblEventos.Text = "0";
            lblPartido.Text = "PARTIDO REINICIADO";
            lblPartido.BackColor = Color.Red;
        }

        private void mnuIniciar_Click(object sender, EventArgs e)
        {
            lblPartido.Text = "PARTIDO EN CURSO";
            lblPartido.BackColor = Color.LightGreen;
        }

        private void mnuFinalizar_Click(object sender, EventArgs e)
        {
            timer1.Stop();

            PartidoEnCurso = false;


            lblEstado.Text = "PARTIDO FINALIZADO";
            lblUltimoEvento.Text = $"Fin del partido en el minuto {txtMinuto.Text}'";
            lblPartido.Text = $"Partido Finalizado";
            lblPartido.BackColor = Color.Red;

            string local = string.IsNullOrWhiteSpace(txtEquipoLocal.Text) ? "Local" : txtEquipoLocal.Text;
            string visitante = string.IsNullOrWhiteSpace(txtEquipoVisitante.Text) ? "Visitante" : txtEquipoVisitante.Text;

            MessageBox.Show(
                $"El partido ha finalizado.\n\n" +
                $"Resultado Final:\n" +
                $"{local} {GolesLocales} - {GolesVisitante} {visitante}\n\n" +
                $"Tiempo jugado: {txtMinuto.Text} minutos.",
                "Partido Finalizado",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information

            );
        }

        private void mnuGuardar_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Archivo de texto (.txt)|.txt";
            saveFileDialog1.Title = "Guardar Resumen del Partido";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string reporte = $@"=== RESUMEN DEL PARTIDO ===
                 Equipo Local: {txtEquipoLocal.Text} ({GolesLocales})
                 Equipo Visitante: {txtEquipoVisitante.Text} ({GolesVisitante})
                 Árbitro: {txtArbitro.Text}
                 Estadio: {txtEstadio.Text}
                 Minutos jugados: {txtMinuto.Text}
                 Total de eventos: {TotalEventos}";

                System.IO.File.WriteAllText(saveFileDialog1.FileName, reporte);
                MessageBox.Show("¡Partido guardado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
        }

        private void mnuAcercaDe_Click(object sender, EventArgs e)
        {
            MessageBox.Show("¡Sistema gestion de marcador partido!. \n" +
                 "(Desarrollado por: Gerald)", "Version 1.0", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void ayudaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}

namespace Sistema_Gestion_Marcador_de_Futbol
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            groupBox1 = new GroupBox();
            lblPartido = new Label();
            label7 = new Label();
            groupBox3 = new GroupBox();
            lblGolVisitante = new Label();
            txtEquipoVisitante = new TextBox();
            label5 = new Label();
            label4 = new Label();
            groupBox2 = new GroupBox();
            lblGolesLocal = new Label();
            txtEquipoLocal = new TextBox();
            label2 = new Label();
            label1 = new Label();
            menuStrip1 = new MenuStrip();
            partidoToolStripMenuItem = new ToolStripMenuItem();
            mnuNuevoPartido = new ToolStripMenuItem();
            mnuIniciar = new ToolStripMenuItem();
            mnuFinalizar = new ToolStripMenuItem();
            equiposToolStripMenuItem = new ToolStripMenuItem();
            mnuEquipoLocal = new ToolStripMenuItem();
            mnuEquipoVisitante = new ToolStripMenuItem();
            herramientasToolStripMenuItem = new ToolStripMenuItem();
            mnuGuardar = new ToolStripMenuItem();
            ayudaToolStripMenuItem = new ToolStripMenuItem();
            mnuAcercaDe = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            tlsIniciar = new ToolStripButton();
            tlsNuevo = new ToolStripButton();
            tlsGolLocal = new ToolStripButton();
            tlsGolVisitante = new ToolStripButton();
            tlsGuardar = new ToolStripButton();
            tlsFinalizar = new ToolStripButton();
            tlsSalir = new ToolStripButton();
            groupBox4 = new GroupBox();
            txtMinuto = new TextBox();
            label12 = new Label();
            txtEstadio = new TextBox();
            label11 = new Label();
            txtArbitro = new TextBox();
            label10 = new Label();
            label9 = new Label();
            groupBox5 = new GroupBox();
            groupBox6 = new GroupBox();
            lblUltimoEvento = new Label();
            groupBox7 = new GroupBox();
            groupBox8 = new GroupBox();
            lblEventos = new Label();
            label8 = new Label();
            btnGolLocal = new Button();
            btnGolVisitante = new Button();
            btnTarjetaAmarilla = new Button();
            btnTarjetaRoja = new Button();
            btnReiniciarMarcador = new Button();
            saveFileDialog1 = new SaveFileDialog();
            colorDialog1 = new ColorDialog();
            timer1 = new System.Windows.Forms.Timer(components);
            label16 = new Label();
            lblEstado = new Label();
            toolStripContainer1 = new ToolStripContainer();
            groupBox1.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox6.SuspendLayout();
            groupBox7.SuspendLayout();
            groupBox8.SuspendLayout();
            toolStripContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblPartido);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(groupBox3);
            groupBox1.Controls.Add(txtEquipoVisitante);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(groupBox2);
            groupBox1.Controls.Add(txtEquipoLocal);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(21, 99);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(881, 275);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // lblPartido
            // 
            lblPartido.AutoSize = true;
            lblPartido.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPartido.Location = new Point(328, 228);
            lblPartido.Name = "lblPartido";
            lblPartido.Size = new Size(164, 25);
            lblPartido.TabIndex = 9;
            lblPartido.Text = "Partido Sin Iniciar";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(374, 188);
            label7.Name = "label7";
            label7.Size = new Size(70, 25);
            label7.TabIndex = 7;
            label7.Text = "Estado:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblGolVisitante);
            groupBox3.Location = new Point(551, 101);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(300, 150);
            groupBox3.TabIndex = 6;
            groupBox3.TabStop = false;
            // 
            // lblGolVisitante
            // 
            lblGolVisitante.AutoSize = true;
            lblGolVisitante.Font = new Font("Segoe UI Black", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGolVisitante.Location = new Point(109, 51);
            lblGolVisitante.Name = "lblGolVisitante";
            lblGolVisitante.Size = new Size(83, 96);
            lblGolVisitante.TabIndex = 1;
            lblGolVisitante.Text = "0";
            // 
            // txtEquipoVisitante
            // 
            txtEquipoVisitante.Location = new Point(529, 64);
            txtEquipoVisitante.Name = "txtEquipoVisitante";
            txtEquipoVisitante.Size = new Size(322, 31);
            txtEquipoVisitante.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(695, 39);
            label5.Name = "label5";
            label5.Size = new Size(144, 25);
            label5.TabIndex = 4;
            label5.Text = "Equipo Visitante:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Black", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(378, 64);
            label4.Name = "label4";
            label4.Size = new Size(69, 96);
            label4.TabIndex = 1;
            label4.Text = "-";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblGolesLocal);
            groupBox2.Location = new Point(6, 104);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(300, 150);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            // 
            // lblGolesLocal
            // 
            lblGolesLocal.AutoSize = true;
            lblGolesLocal.Font = new Font("Segoe UI Black", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGolesLocal.Location = new Point(104, 51);
            lblGolesLocal.Name = "lblGolesLocal";
            lblGolesLocal.Size = new Size(83, 96);
            lblGolesLocal.TabIndex = 0;
            lblGolesLocal.Text = "0";
            // 
            // txtEquipoLocal
            // 
            txtEquipoLocal.Location = new Point(6, 67);
            txtEquipoLocal.Name = "txtEquipoLocal";
            txtEquipoLocal.Size = new Size(318, 31);
            txtEquipoLocal.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 39);
            label2.Name = "label2";
            label2.Size = new Size(117, 25);
            label2.TabIndex = 1;
            label2.Text = "Equipo Local:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 0);
            label1.Name = "label1";
            label1.Size = new Size(112, 25);
            label1.TabIndex = 0;
            label1.Text = "MARCADOR";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { partidoToolStripMenuItem, equiposToolStripMenuItem, herramientasToolStripMenuItem, ayudaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1242, 33);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // partidoToolStripMenuItem
            // 
            partidoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuNuevoPartido, mnuIniciar, mnuFinalizar });
            partidoToolStripMenuItem.Name = "partidoToolStripMenuItem";
            partidoToolStripMenuItem.Size = new Size(84, 29);
            partidoToolStripMenuItem.Text = "Partido";
            // 
            // mnuNuevoPartido
            // 
            mnuNuevoPartido.Name = "mnuNuevoPartido";
            mnuNuevoPartido.Size = new Size(227, 34);
            mnuNuevoPartido.Text = "Nuevo Partido";
            mnuNuevoPartido.Click += mnuNuevoPartido_Click;
            // 
            // mnuIniciar
            // 
            mnuIniciar.Name = "mnuIniciar";
            mnuIniciar.Size = new Size(227, 34);
            mnuIniciar.Text = "Iniciar";
            mnuIniciar.Click += mnuIniciar_Click;
            // 
            // mnuFinalizar
            // 
            mnuFinalizar.Name = "mnuFinalizar";
            mnuFinalizar.Size = new Size(227, 34);
            mnuFinalizar.Text = "Finalizar";
            mnuFinalizar.Click += mnuFinalizar_Click;
            // 
            // equiposToolStripMenuItem
            // 
            equiposToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuEquipoLocal, mnuEquipoVisitante });
            equiposToolStripMenuItem.Name = "equiposToolStripMenuItem";
            equiposToolStripMenuItem.Size = new Size(92, 29);
            equiposToolStripMenuItem.Text = "Equipos";
            // 
            // mnuEquipoLocal
            // 
            mnuEquipoLocal.Name = "mnuEquipoLocal";
            mnuEquipoLocal.Size = new Size(242, 34);
            mnuEquipoLocal.Text = "Equipo Local";
            // 
            // mnuEquipoVisitante
            // 
            mnuEquipoVisitante.Name = "mnuEquipoVisitante";
            mnuEquipoVisitante.Size = new Size(242, 34);
            mnuEquipoVisitante.Text = "Equipo Visitante";
            // 
            // herramientasToolStripMenuItem
            // 
            herramientasToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuGuardar });
            herramientasToolStripMenuItem.Name = "herramientasToolStripMenuItem";
            herramientasToolStripMenuItem.Size = new Size(133, 29);
            herramientasToolStripMenuItem.Text = "Herramientas";
            // 
            // mnuGuardar
            // 
            mnuGuardar.Name = "mnuGuardar";
            mnuGuardar.Size = new Size(177, 34);
            mnuGuardar.Text = "Guardar";
            mnuGuardar.Click += mnuGuardar_Click;
            // 
            // ayudaToolStripMenuItem
            // 
            ayudaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { mnuAcercaDe });
            ayudaToolStripMenuItem.Name = "ayudaToolStripMenuItem";
            ayudaToolStripMenuItem.Size = new Size(79, 29);
            ayudaToolStripMenuItem.Text = "Ayuda";
            ayudaToolStripMenuItem.Click += ayudaToolStripMenuItem_Click;
            // 
            // mnuAcercaDe
            // 
            mnuAcercaDe.Name = "mnuAcercaDe";
            mnuAcercaDe.Size = new Size(270, 34);
            mnuAcercaDe.Text = "Acerca De";
            mnuAcercaDe.Click += mnuAcercaDe_Click;
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(24, 24);
            toolStrip1.Items.AddRange(new ToolStripItem[] { tlsIniciar, tlsNuevo, tlsGolLocal, tlsGolVisitante, tlsGuardar, tlsFinalizar, tlsSalir });
            toolStrip1.Location = new Point(0, 33);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(1242, 58);
            toolStrip1.TabIndex = 2;
            toolStrip1.Text = "toolStrip1";
            // 
            // tlsIniciar
            // 
            tlsIniciar.Image = (Image)resources.GetObject("tlsIniciar.Image");
            tlsIniciar.ImageTransparentColor = Color.Magenta;
            tlsIniciar.Name = "tlsIniciar";
            tlsIniciar.Size = new Size(62, 53);
            tlsIniciar.Text = "Iniciar";
            tlsIniciar.TextDirection = ToolStripTextDirection.Horizontal;
            tlsIniciar.TextImageRelation = TextImageRelation.ImageAboveText;
            tlsIniciar.Click += tlsIniciar_Click;
            // 
            // tlsNuevo
            // 
            tlsNuevo.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tlsNuevo.Image = (Image)resources.GetObject("tlsNuevo.Image");
            tlsNuevo.ImageTransparentColor = Color.Magenta;
            tlsNuevo.Name = "tlsNuevo";
            tlsNuevo.Size = new Size(68, 53);
            tlsNuevo.Text = "Nuevo";
            tlsNuevo.TextDirection = ToolStripTextDirection.Horizontal;
            tlsNuevo.TextImageRelation = TextImageRelation.ImageAboveText;
            tlsNuevo.Click += tlsNuevo_Click;
            // 
            // tlsGolLocal
            // 
            tlsGolLocal.Image = (Image)resources.GetObject("tlsGolLocal.Image");
            tlsGolLocal.ImageTransparentColor = Color.Magenta;
            tlsGolLocal.Name = "tlsGolLocal";
            tlsGolLocal.Size = new Size(88, 53);
            tlsGolLocal.Text = "Gol Local";
            tlsGolLocal.TextImageRelation = TextImageRelation.ImageAboveText;
            tlsGolLocal.Click += tlsGolLocal_Click;
            // 
            // tlsGolVisitante
            // 
            tlsGolVisitante.Image = (Image)resources.GetObject("tlsGolVisitante.Image");
            tlsGolVisitante.ImageTransparentColor = Color.Magenta;
            tlsGolVisitante.Name = "tlsGolVisitante";
            tlsGolVisitante.Size = new Size(115, 53);
            tlsGolVisitante.Text = "Gol Visitante";
            tlsGolVisitante.TextImageRelation = TextImageRelation.ImageAboveText;
            tlsGolVisitante.Click += tlsGolVisitante_Click;
            // 
            // tlsGuardar
            // 
            tlsGuardar.Image = (Image)resources.GetObject("tlsGuardar.Image");
            tlsGuardar.ImageTransparentColor = Color.Magenta;
            tlsGuardar.Name = "tlsGuardar";
            tlsGuardar.Size = new Size(79, 53);
            tlsGuardar.Text = "Guardar";
            tlsGuardar.TextImageRelation = TextImageRelation.ImageAboveText;
            tlsGuardar.Click += tlsGuardar_Click;
            // 
            // tlsFinalizar
            // 
            tlsFinalizar.Image = (Image)resources.GetObject("tlsFinalizar.Image");
            tlsFinalizar.ImageTransparentColor = Color.Magenta;
            tlsFinalizar.Name = "tlsFinalizar";
            tlsFinalizar.Size = new Size(79, 53);
            tlsFinalizar.Text = "Finalizar";
            tlsFinalizar.TextImageRelation = TextImageRelation.ImageAboveText;
            tlsFinalizar.Click += tlsFinalizar_Click;
            // 
            // tlsSalir
            // 
            tlsSalir.Image = (Image)resources.GetObject("tlsSalir.Image");
            tlsSalir.ImageTransparentColor = Color.Magenta;
            tlsSalir.Name = "tlsSalir";
            tlsSalir.Size = new Size(49, 53);
            tlsSalir.Text = "Salir";
            tlsSalir.TextImageRelation = TextImageRelation.ImageAboveText;
            tlsSalir.Click += tlsSalir_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(txtMinuto);
            groupBox4.Controls.Add(label12);
            groupBox4.Controls.Add(txtEstadio);
            groupBox4.Controls.Add(label11);
            groupBox4.Controls.Add(txtArbitro);
            groupBox4.Controls.Add(label10);
            groupBox4.Controls.Add(label9);
            groupBox4.Location = new Point(914, 99);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(300, 275);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            // 
            // txtMinuto
            // 
            txtMinuto.Location = new Point(6, 220);
            txtMinuto.Name = "txtMinuto";
            txtMinuto.Size = new Size(147, 31);
            txtMinuto.TabIndex = 6;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(6, 195);
            label12.Name = "label12";
            label12.Size = new Size(73, 25);
            label12.TabIndex = 5;
            label12.Text = "Minuto:";
            // 
            // txtEstadio
            // 
            txtEstadio.Location = new Point(6, 142);
            txtEstadio.Name = "txtEstadio";
            txtEstadio.Size = new Size(275, 31);
            txtEstadio.TabIndex = 4;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(6, 114);
            label11.Name = "label11";
            label11.Size = new Size(74, 25);
            label11.TabIndex = 3;
            label11.Text = "Estadio:";
            // 
            // txtArbitro
            // 
            txtArbitro.Location = new Point(6, 67);
            txtArbitro.Name = "txtArbitro";
            txtArbitro.Size = new Size(275, 31);
            txtArbitro.TabIndex = 2;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 39);
            label10.Name = "label10";
            label10.Size = new Size(72, 25);
            label10.TabIndex = 1;
            label10.Text = "Arbitro:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 0);
            label9.Name = "label9";
            label9.Size = new Size(247, 25);
            label9.TabIndex = 0;
            label9.Text = "INFORMACION DEL PARTIDO";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(groupBox6);
            groupBox5.Location = new Point(21, 397);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(887, 104);
            groupBox5.TabIndex = 4;
            groupBox5.TabStop = false;
            groupBox5.Text = "ULTIMO EVENTO";
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(lblUltimoEvento);
            groupBox6.Location = new Point(6, 27);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(875, 59);
            groupBox6.TabIndex = 0;
            groupBox6.TabStop = false;
            // 
            // lblUltimoEvento
            // 
            lblUltimoEvento.AutoSize = true;
            lblUltimoEvento.Location = new Point(279, 22);
            lblUltimoEvento.Name = "lblUltimoEvento";
            lblUltimoEvento.Size = new Size(124, 25);
            lblUltimoEvento.TabIndex = 5;
            lblUltimoEvento.Text = "Ultimo Evento";
            // 
            // groupBox7
            // 
            groupBox7.Controls.Add(groupBox8);
            groupBox7.Controls.Add(label8);
            groupBox7.Location = new Point(914, 397);
            groupBox7.Name = "groupBox7";
            groupBox7.Size = new Size(300, 104);
            groupBox7.TabIndex = 5;
            groupBox7.TabStop = false;
            groupBox7.Text = "EVENTO DEL PARTIDO";
            // 
            // groupBox8
            // 
            groupBox8.Controls.Add(lblEventos);
            groupBox8.Location = new Point(184, 49);
            groupBox8.Name = "groupBox8";
            groupBox8.Size = new Size(97, 47);
            groupBox8.TabIndex = 6;
            groupBox8.TabStop = false;
            // 
            // lblEventos
            // 
            lblEventos.AutoSize = true;
            lblEventos.Location = new Point(37, 19);
            lblEventos.Name = "lblEventos";
            lblEventos.Size = new Size(22, 25);
            lblEventos.TabIndex = 6;
            lblEventos.Text = "0";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 38);
            label8.Name = "label8";
            label8.Size = new Size(172, 25);
            label8.TabIndex = 6;
            label8.Text = "Eventos registrados:";
            // 
            // btnGolLocal
            // 
            btnGolLocal.Location = new Point(21, 507);
            btnGolLocal.Name = "btnGolLocal";
            btnGolLocal.Size = new Size(193, 34);
            btnGolLocal.TabIndex = 6;
            btnGolLocal.Text = "Gol Local";
            btnGolLocal.UseVisualStyleBackColor = true;
            btnGolLocal.Click += btnGolLocal_Click;
            // 
            // btnGolVisitante
            // 
            btnGolVisitante.Location = new Point(237, 507);
            btnGolVisitante.Name = "btnGolVisitante";
            btnGolVisitante.Size = new Size(193, 34);
            btnGolVisitante.TabIndex = 7;
            btnGolVisitante.Text = "Gol Visitante";
            btnGolVisitante.UseVisualStyleBackColor = true;
            btnGolVisitante.Click += btnGolVisitante_Click;
            // 
            // btnTarjetaAmarilla
            // 
            btnTarjetaAmarilla.Location = new Point(458, 507);
            btnTarjetaAmarilla.Name = "btnTarjetaAmarilla";
            btnTarjetaAmarilla.Size = new Size(193, 34);
            btnTarjetaAmarilla.TabIndex = 8;
            btnTarjetaAmarilla.Text = "Tarjeta Amarilla";
            btnTarjetaAmarilla.UseVisualStyleBackColor = true;
            btnTarjetaAmarilla.Click += btnTarjetaAmarilla_Click;
            // 
            // btnTarjetaRoja
            // 
            btnTarjetaRoja.Location = new Point(667, 507);
            btnTarjetaRoja.Name = "btnTarjetaRoja";
            btnTarjetaRoja.Size = new Size(193, 34);
            btnTarjetaRoja.TabIndex = 9;
            btnTarjetaRoja.Text = "Tarjeta Roja";
            btnTarjetaRoja.UseVisualStyleBackColor = true;
            btnTarjetaRoja.Click += btnTarjetaRoja_Click;
            // 
            // btnReiniciarMarcador
            // 
            btnReiniciarMarcador.Location = new Point(881, 507);
            btnReiniciarMarcador.Name = "btnReiniciarMarcador";
            btnReiniciarMarcador.Size = new Size(193, 34);
            btnReiniciarMarcador.TabIndex = 10;
            btnReiniciarMarcador.Text = "Reiniciar Marcador";
            btnReiniciarMarcador.UseVisualStyleBackColor = true;
            btnReiniciarMarcador.Click += btnReiniciarMarcador_Click;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(21, 560);
            label16.Name = "label16";
            label16.Size = new Size(164, 25);
            label16.TabIndex = 11;
            label16.Text = "Estado del sistema:";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(191, 560);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(22, 25);
            lblEstado.TabIndex = 12;
            lblEstado.Text = "0";
            // 
            // toolStripContainer1
            // 
            // 
            // toolStripContainer1.ContentPanel
            // 
            toolStripContainer1.ContentPanel.Size = new Size(10, 0);
            toolStripContainer1.Location = new Point(3, 397);
            toolStripContainer1.Name = "toolStripContainer1";
            toolStripContainer1.Size = new Size(10, 10);
            toolStripContainer1.TabIndex = 13;
            toolStripContainer1.Text = "toolStripContainer1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1242, 594);
            Controls.Add(toolStripContainer1);
            Controls.Add(lblEstado);
            Controls.Add(label16);
            Controls.Add(btnReiniciarMarcador);
            Controls.Add(btnTarjetaRoja);
            Controls.Add(btnTarjetaAmarilla);
            Controls.Add(btnGolVisitante);
            Controls.Add(btnGolLocal);
            Controls.Add(groupBox7);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(toolStrip1);
            Controls.Add(groupBox1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            groupBox7.ResumeLayout(false);
            groupBox7.PerformLayout();
            groupBox8.ResumeLayout(false);
            groupBox8.PerformLayout();
            toolStripContainer1.ResumeLayout(false);
            toolStripContainer1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label2;
        private Label label1;
        private GroupBox groupBox3;
        private TextBox txtEquipoVisitante;
        private Label label5;
        private Label label4;
        private GroupBox groupBox2;
        private Label lblGolesLocal;
        private TextBox txtEquipoLocal;
        private Label lblGolVisitante;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem partidoToolStripMenuItem;
        private ToolStripMenuItem equiposToolStripMenuItem;
        private ToolStripMenuItem herramientasToolStripMenuItem;
        private ToolStripMenuItem ayudaToolStripMenuItem;
        private ToolStrip toolStrip1;
        private Label label7;
        private ToolStripButton tlsNuevo;
        private ToolStripButton tlsGolLocal;
        private ToolStripButton tlsGolVisitante;
        private ToolStripButton tlsGuardar;
        private ToolStripButton tlsFinalizar;
        private ToolStripButton tlsSalir;
        private GroupBox groupBox4;
        private Label label9;
        private TextBox txtMinuto;
        private Label label12;
        private TextBox txtEstadio;
        private Label label11;
        private TextBox txtArbitro;
        private Label label10;
        private Label lblPartido;
        private GroupBox groupBox5;
        private GroupBox groupBox6;
        private Label lblUltimoEvento;
        private GroupBox groupBox7;
        private GroupBox groupBox8;
        private Label lblEventos;
        private Label label8;
        private Button btnGolLocal;
        private Button btnGolVisitante;
        private Button btnTarjetaAmarilla;
        private Button btnTarjetaRoja;
        private Button btnReiniciarMarcador;
        private SaveFileDialog saveFileDialog1;
        private ColorDialog colorDialog1;
        private System.Windows.Forms.Timer timer1;
        private Label label16;
        private Label lblEstado;
        private ToolStripContainer toolStripContainer1;
        private ToolStripButton tlsIniciar;
        private ToolStripMenuItem mnuNuevoPartido;
        private ToolStripMenuItem mnuIniciar;
        private ToolStripMenuItem mnuFinalizar;
        private ToolStripMenuItem mnuEquipoLocal;
        private ToolStripMenuItem mnuEquipoVisitante;
        private ToolStripMenuItem mnuGuardar;
        private ToolStripMenuItem mnuAcercaDe;
    }
}

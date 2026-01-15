namespace pruebasafari.View
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnIniciarAutomatico;
        private System.Windows.Forms.Button btnPausar;
        private System.Windows.Forms.Button btnPaso;
        private System.Windows.Forms.Button btnDiezPasos;
        private System.Windows.Forms.Button btnCuatroPasos;//Recupera 2 inicializo
        private System.Windows.Forms.Button btnReiniciar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label lblTurno;
        private System.Windows.Forms.Label lblMomento;
        private System.Windows.Forms.Label lblEstadisticas;
        private System.Windows.Forms.Panel panelMapa;
        private System.Windows.Forms.Panel panelDerecha;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuOpcionesPrincipales;
        private System.Windows.Forms.ToolStripMenuItem menuIniciarAutomatico;
        private System.Windows.Forms.ToolStripMenuItem menuPausar;
        private System.Windows.Forms.ToolStripMenuItem menuPaso;
        private System.Windows.Forms.ToolStripMenuItem menuDiezPasos;
        private System.Windows.Forms.ToolStripMenuItem menuCuatroPasos;//Recupera 2 inicializo


        private System.Windows.Forms.ToolStripMenuItem menuReiniciar;
        private System.Windows.Forms.ToolStripMenuItem menuSalir;
        private System.Windows.Forms.ToolStripMenuItem menuAyuda;
        private System.Windows.Forms.ToolStripMenuItem menuComoJugar;
        private System.Windows.Forms.ToolStripMenuItem menuDiaNoche;
        private System.Windows.Forms.ToolStripMenuItem menuCazador;
        private System.Windows.Forms.ToolStripMenuItem menuAcercaDe;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.btnIniciarAutomatico = new System.Windows.Forms.Button();
            this.btnPausar = new System.Windows.Forms.Button();
            this.btnPaso = new System.Windows.Forms.Button();
            this.btnDiezPasos = new System.Windows.Forms.Button();
            this.btnCuatroPasos = new System.Windows.Forms.Button();//Recupera 2 Inicializo

            this.btnReiniciar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.lblTurno = new System.Windows.Forms.Label();
            this.lblMomento = new System.Windows.Forms.Label();
            this.lblEstadisticas = new System.Windows.Forms.Label();
            this.panelMapa = new System.Windows.Forms.Panel();
            this.panelDerecha = new System.Windows.Forms.Panel();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.menuOpcionesPrincipales = new System.Windows.Forms.ToolStripMenuItem();
            this.menuIniciarAutomatico = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPausar = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPaso = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDiezPasos = new System.Windows.Forms.ToolStripMenuItem();

            this.menuCuatroPasos = new System.Windows.Forms.ToolStripMenuItem();//Recupera 2 Inicializo
            this.menuReiniciar = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSalir = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAyuda = new System.Windows.Forms.ToolStripMenuItem();
            this.menuComoJugar = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDiaNoche = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCazador = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAcercaDe = new System.Windows.Forms.ToolStripMenuItem();
            this.panelDerecha.SuspendLayout();
            this.menuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuOpcionesPrincipales,
            this.menuAyuda});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1180, 24);
            this.menuStrip.TabIndex = 12;
            this.menuStrip.Text = "menuStrip";
            // 
            // menuOpcionesPrincipales
            // 
            this.menuOpcionesPrincipales.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuIniciarAutomatico,
            this.menuPausar,
            this.menuPaso,
            this.menuDiezPasos,
            this.menuCuatroPasos,//Recupera 2 lo añado a las opciones principales
            this.menuReiniciar,
            new System.Windows.Forms.ToolStripSeparator(),
            this.menuSalir});
            this.menuOpcionesPrincipales.Name = "menuOpcionesPrincipales";
            this.menuOpcionesPrincipales.Size = new System.Drawing.Size(125, 20);
            this.menuOpcionesPrincipales.Text = "Opciones principales";
            // 
            // menuIniciarAutomatico
            // 
            this.menuIniciarAutomatico.Name = "menuIniciarAutomatico";
            this.menuIniciarAutomatico.Size = new System.Drawing.Size(180, 22);
            this.menuIniciarAutomatico.Text = "▶ Iniciar Automático";
            this.menuIniciarAutomatico.Click += new System.EventHandler(this.btnIniciarAutomatico_Click);
            // 
            // menuPausar
            // 
            this.menuPausar.Enabled = false;
            this.menuPausar.Name = "menuPausar";
            this.menuPausar.Size = new System.Drawing.Size(180, 22);
            this.menuPausar.Text = "⏸ Pausar";
            this.menuPausar.Click += new System.EventHandler(this.btnPausar_Click);
            // 
            // menuPaso
            // 
            this.menuPaso.Name = "menuPaso";
            this.menuPaso.Size = new System.Drawing.Size(180, 22);
            this.menuPaso.Text = "➡ 1 Paso";
            this.menuPaso.Click += new System.EventHandler(this.btnPaso_Click);
            // 
            // menuDiezPasos
            // 
            this.menuDiezPasos.Name = "menuDiezPasos";
            this.menuDiezPasos.Size = new System.Drawing.Size(180, 22);
            this.menuDiezPasos.Text = "⏩ 10 Pasos";
            this.menuDiezPasos.Click += new System.EventHandler(this.btnDiezPasos_Click);

            //Recupera 2 menucuatropasos
            this.menuCuatroPasos.Name = "menuCuatropasos";
            this.menuCuatroPasos.Size = new System.Drawing.Size(180, 22);
            this.menuCuatroPasos.Text = " 4 Pasos";
            this.menuCuatroPasos.Click += new System.EventHandler(this.btnCuatroPasos_Click);
            // 
            // menuReiniciar
            // 
            this.menuReiniciar.Name = "menuReiniciar";
            this.menuReiniciar.Size = new System.Drawing.Size(180, 22);
            this.menuReiniciar.Text = "🔄 Reiniciar Safari";
            this.menuReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            // 
            // menuSalir
            // 
            this.menuSalir.Name = "menuSalir";
            this.menuSalir.Size = new System.Drawing.Size(180, 22);
            this.menuSalir.Text = "❌ Salir";
            this.menuSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // menuAyuda
            // 
            this.menuAyuda.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuComoJugar,
            this.menuDiaNoche,
            this.menuCazador,
            new System.Windows.Forms.ToolStripSeparator(),
            this.menuAcercaDe});
            this.menuAyuda.Name = "menuAyuda";
            this.menuAyuda.Size = new System.Drawing.Size(53, 20);
            this.menuAyuda.Text = "Ayuda";
            // 
            // menuComoJugar
            // 
            this.menuComoJugar.Name = "menuComoJugar";
            this.menuComoJugar.Size = new System.Drawing.Size(180, 22);
            this.menuComoJugar.Text = "Cómo jugar";
            this.menuComoJugar.Click += new System.EventHandler(this.menuComoJugar_Click);
            // 
            // menuDiaNoche
            // 
            this.menuDiaNoche.Name = "menuDiaNoche";
            this.menuDiaNoche.Size = new System.Drawing.Size(180, 22);
            this.menuDiaNoche.Text = "🌗 Día y Noche";
            this.menuDiaNoche.Click += new System.EventHandler(this.menuDiaNoche_Click);
            // 
            // menuCazador
            // 
            this.menuCazador.Name = "menuCazador";
            this.menuCazador.Size = new System.Drawing.Size(180, 22);
            this.menuCazador.Text = "🎯 Cazador";
            this.menuCazador.Click += new System.EventHandler(this.menuCazador_Click);
            // 
            // menuAcercaDe
            // 
            this.menuAcercaDe.Name = "menuAcercaDe";
            this.menuAcercaDe.Size = new System.Drawing.Size(180, 22);
            this.menuAcercaDe.Text = "Acerca de";
            this.menuAcercaDe.Click += new System.EventHandler(this.menuAcercaDe_Click);
            // 
            // btnIniciarAutomatico
            // 
            this.btnIniciarAutomatico.BackColor = System.Drawing.Color.LimeGreen;
            this.btnIniciarAutomatico.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnIniciarAutomatico.Location = new System.Drawing.Point(15, 15);
            this.btnIniciarAutomatico.Name = "btnIniciarAutomatico";
            this.btnIniciarAutomatico.Size = new System.Drawing.Size(170, 40);
            this.btnIniciarAutomatico.TabIndex = 0;
            this.btnIniciarAutomatico.Text = "▶ Iniciar Automático";
            this.btnIniciarAutomatico.UseVisualStyleBackColor = false;
            this.btnIniciarAutomatico.Click += new System.EventHandler(this.btnIniciarAutomatico_Click);
            // 
            // btnPausar
            // 
            this.btnPausar.BackColor = System.Drawing.Color.Orange;
            this.btnPausar.Enabled = false;
            this.btnPausar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnPausar.Location = new System.Drawing.Point(15, 65);
            this.btnPausar.Name = "btnPausar";
            this.btnPausar.Size = new System.Drawing.Size(170, 40);
            this.btnPausar.TabIndex = 1;
            this.btnPausar.Text = "⏸ Pausar";
            this.btnPausar.UseVisualStyleBackColor = false;
            this.btnPausar.Click += new System.EventHandler(this.btnPausar_Click);
            // 
            // btnPaso
            // 
            this.btnPaso.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnPaso.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnPaso.Location = new System.Drawing.Point(15, 115);
            this.btnPaso.Name = "btnPaso";
            this.btnPaso.Size = new System.Drawing.Size(170, 40);
            this.btnPaso.TabIndex = 2;
            this.btnPaso.Text = "➡ 1 Paso";
            this.btnPaso.UseVisualStyleBackColor = false;
            this.btnPaso.Click += new System.EventHandler(this.btnPaso_Click);
            // 
            // btnDiezPasos
            // 
            this.btnDiezPasos.BackColor = System.Drawing.Color.Violet;
            this.btnDiezPasos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnDiezPasos.Location = new System.Drawing.Point(15, 165);
            this.btnDiezPasos.Name = "btnDiezPasos";
            this.btnDiezPasos.Size = new System.Drawing.Size(170, 40);
            this.btnDiezPasos.TabIndex = 3;
            this.btnDiezPasos.Text = "⏩ 10 Pasos";
            this.btnDiezPasos.UseVisualStyleBackColor = false;
            this.btnDiezPasos.Click += new System.EventHandler(this.btnDiezPasos_Click);
           
            //Recupera 2 boton 4 pasos desde donde estan todos 
            this.btnCuatroPasos.BackColor = System.Drawing.Color.Violet;
            this.btnCuatroPasos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnCuatroPasos.Location = new System.Drawing.Point(15, 500);
            this.btnCuatroPasos.Name = "btnCuatroPasos";
            this.btnCuatroPasos.Size = new System.Drawing.Size(170, 40);
            this.btnCuatroPasos.TabIndex = 3;
            this.btnCuatroPasos.Text = "4 Pasos";
            this.btnCuatroPasos.UseVisualStyleBackColor = false;
            this.btnCuatroPasos.Click += new System.EventHandler(this.btnCuatroPasos_Click);
            // 
            // btnReiniciar
            // 
            this.btnReiniciar.BackColor = System.Drawing.Color.Gold;
            this.btnReiniciar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnReiniciar.Location = new System.Drawing.Point(15, 215);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new System.Drawing.Size(170, 40);
            this.btnReiniciar.TabIndex = 4;
            this.btnReiniciar.Text = "🔄 Reiniciar Safari";
            this.btnReiniciar.UseVisualStyleBackColor = false;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSalir.BackColor = System.Drawing.Color.DarkGray;
            this.btnSalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnSalir.Location = new System.Drawing.Point(15, 618);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(170, 40);
            this.btnSalir.TabIndex = 5;
            this.btnSalir.Text = "❌ Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            // 
            // lblTurno
            // 
            this.lblTurno.AutoSize = true;
            this.lblTurno.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblTurno.Location = new System.Drawing.Point(15, 280);
            this.lblTurno.Name = "lblTurno";
            this.lblTurno.Size = new System.Drawing.Size(68, 17);
            this.lblTurno.TabIndex = 6;
            this.lblTurno.Text = "Turno: 0";
            // 
            // lblMomento
            // 
            this.lblMomento.BackColor = System.Drawing.Color.Yellow;
            this.lblMomento.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblMomento.Location = new System.Drawing.Point(15, 305);
            this.lblMomento.Name = "lblMomento";
            this.lblMomento.Size = new System.Drawing.Size(170, 30);
            this.lblMomento.TabIndex = 7;
            this.lblMomento.Text = "DÍA";
            this.lblMomento.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEstadisticas
            // 
            this.lblEstadisticas.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblEstadisticas.Location = new System.Drawing.Point(15, 345);
            this.lblEstadisticas.Name = "lblEstadisticas";
            this.lblEstadisticas.Size = new System.Drawing.Size(170, 80);
            this.lblEstadisticas.Text = "Plantas: 0\r\nGacelas: 0\r\nLeones: 0\r\nCazadores: 0";
            // 
            // panelMapa
            // 
            this.panelMapa.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelMapa.BackColor = System.Drawing.Color.White;
            this.panelMapa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMapa.Location = new System.Drawing.Point(10, 34);
            this.panelMapa.Name = "panelMapa";
            this.panelMapa.Size = new System.Drawing.Size(950, 636);
            this.panelMapa.TabIndex = 10;
            // 
            // panelDerecha
            // 
            this.panelDerecha.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelDerecha.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelDerecha.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDerecha.Controls.Add(this.btnIniciarAutomatico);
            this.panelDerecha.Controls.Add(this.btnPausar);
            this.panelDerecha.Controls.Add(this.btnPaso);
            this.panelDerecha.Controls.Add(this.btnDiezPasos);
            this.panelDerecha.Controls.Add(this.btnCuatroPasos);//Recupera 2 panel de la derecha
            this.panelDerecha.Controls.Add(this.btnReiniciar);
            this.panelDerecha.Controls.Add(this.lblTurno);
            this.panelDerecha.Controls.Add(this.lblMomento);
            this.panelDerecha.Controls.Add(this.lblEstadisticas);
            this.panelDerecha.Controls.Add(this.btnSalir);
            this.panelDerecha.Location = new System.Drawing.Point(970, 34);
            this.panelDerecha.Name = "panelDerecha";
            this.panelDerecha.Size = new System.Drawing.Size(200, 636);
            this.panelDerecha.TabIndex = 11;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1180, 680);
            this.Controls.Add(this.panelDerecha);
            this.Controls.Add(this.panelMapa);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Simulador de Safari - Patrón MVC";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panelDerecha.ResumeLayout(false);
            this.panelDerecha.PerformLayout();
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
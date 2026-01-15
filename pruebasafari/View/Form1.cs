using pruebasafari.Controller;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace pruebasafari.View
{
    /// <summary>
    /// Vista simple que solo muestra informacion.
    /// </summary>
    public partial class MainForm : Form
    {
        private SafariController controlador;
        private Label[,] celdas;
        private System.Windows.Forms.Timer timer;
        private Image imgPlanta, imgGacela, imgLeon, imgCazador, imgVacia, imgElefante; //Recupera 1 añado el nombre del elefante
        private bool juegoTerminado = false;

        public MainForm(SafariController ctrl)
        {
            InitializeComponent();
            controlador = ctrl;
            Inicializar();
        }

        private void Inicializar()
        {
            controlador.MapaActualizado += (s, e) => Actualizar();
            controlador.JuegoTerminado += Controlador_JuegoTerminado;

            timer = new System.Windows.Forms.Timer();
            timer.Interval = 500;
            timer.Tick += Timer_Tick;

            this.Resize += (s, e) => ReconstruirMapa();

            CargarImagenes();
            CrearMapa();
            Actualizar();
            ActivarBotonesInicio();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (!juegoTerminado)
            {
                controlador.Paso();
            }
            else
            {
                timer.Stop();
            }
        }

        private void Controlador_JuegoTerminado(object sender, string mensaje)
        {
            juegoTerminado = true;
            timer.Stop();

            MessageBox.Show(mensaje, "Fin del juego", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ActivarBotonesFinJuego();
            Actualizar();
        }

        private void CargarImagenes()
        {
            try
            {
                string rutaBase = AppDomain.CurrentDomain.BaseDirectory;
                DirectoryInfo dir = new DirectoryInfo(rutaBase);

                while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "img")))
                {
                    dir = dir.Parent;
                }

                if (dir != null)
                {
                    string carpeta = Path.Combine(dir.FullName, "img");

                    string rutaPlanta = Path.Combine(carpeta, "planta.png");
                    string rutaGacela = Path.Combine(carpeta, "gacela.png");
                    string rutaLeon = Path.Combine(carpeta, "leon.png");
                    string rutaCazador = Path.Combine(carpeta, "cazador.png");
                    string rutaVacia = Path.Combine(carpeta, "tierra.png");
                    string rutaElefante = Path.Combine(carpeta, "elefante.png"); //Recupera 1 añado la ruta



                    if (File.Exists(rutaPlanta))
                        imgPlanta = Image.FromFile(rutaPlanta);
                    if (File.Exists(rutaGacela))
                        imgGacela = Image.FromFile(rutaGacela);
                    if (File.Exists(rutaLeon))
                        imgLeon = Image.FromFile(rutaLeon);
                    if (File.Exists(rutaCazador))
                        imgCazador = Image.FromFile(rutaCazador);
                    if (File.Exists(rutaVacia))
                        imgVacia = Image.FromFile(rutaVacia);
                    if (File.Exists(rutaElefante))
                        imgElefante = Image.FromFile(rutaElefante); //Recupera 1  para comprobar si existe

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error cargando imagenes: {ex.Message}\nSe usara modo texto.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void CrearMapa()
        {
            panelMapa.Controls.Clear();
            int ancho = controlador.ObtenerAncho();
            int alto = controlador.ObtenerAlto();

            if (ancho == 0 || alto == 0) return;

            int tamanoCelda = Math.Min(panelMapa.ClientSize.Width / ancho, panelMapa.ClientSize.Height / alto);
            if (tamanoCelda < 1) tamanoCelda = 1;

            int offsetX = (panelMapa.ClientSize.Width - (tamanoCelda * ancho)) / 2;
            int offsetY = (panelMapa.ClientSize.Height - (tamanoCelda * alto)) / 2;

            celdas = new Label[ancho, alto];
            for (int y = 0; y < alto; y++)
            {
                for (int x = 0; x < ancho; x++)
                {
                    celdas[x, y] = new Label
                    {
                        Size = new Size(tamanoCelda, tamanoCelda),
                        Location = new Point(offsetX + x * tamanoCelda, offsetY + y * tamanoCelda),
                        BorderStyle = BorderStyle.FixedSingle,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = new Font("Consolas", Math.Max(6, tamanoCelda / 3), FontStyle.Bold),
                        BackColor = Color.BurlyWood
                    };
                    panelMapa.Controls.Add(celdas[x, y]);
                }
            }
        }

        private void Actualizar()
        {
            if (celdas == null) return;

            int ancho = controlador.ObtenerAncho();
            int alto = controlador.ObtenerAlto();

            for (int y = 0; y < alto; y++)
            {
                for (int x = 0; x < ancho; x++)
                {
                    string simbolo = controlador.ObtenerSimbolo(x, y);
                    Image img = ObtenerImagen(simbolo);

                    if (img != null)
                    {
                        celdas[x, y].Image = new Bitmap(img, celdas[x, y].Size);
                        celdas[x, y].Text = "";
                    }
                    else
                    {
                        celdas[x, y].Image = null;
                        celdas[x, y].Text = simbolo;
                        celdas[x, y].BackColor = ObtenerColor(simbolo);
                    }
                }
            }

            lblTurno.Text = $"Turno: {controlador.ObtenerTurno()}";
            lblMomento.Text = controlador.ObtenerMomento();
            lblMomento.BackColor = controlador.EsDia() ? Color.Yellow : Color.DarkBlue;
            lblMomento.ForeColor = controlador.EsDia() ? Color.Black : Color.White;
            lblEstadisticas.Text = controlador.ObtenerEstadisticas().Replace(" | ", "\n");
        }

        private Image ObtenerImagen(string simbolo)
        {
            return simbolo switch
            {
                "P" => imgPlanta,
                "G" => imgGacela,
                "L" => imgLeon,
                "C" => imgCazador,
                "E" => imgElefante, ////Recupera 1 por si no existe que se muestre el simbolo
                _ => imgVacia
            };
        }

        private Color ObtenerColor(string simbolo)
        {
            return simbolo switch
            {
                "P" => Color.LightGreen,
                "G" => Color.LightYellow,
                "L" => Color.Orange,
                "C" => Color.Red,
                "E" => Color.Gray,
                _ => Color.BurlyWood
            };
        }

        private void ReconstruirMapa()
        {
            if (controlador.Safari != null)
            {
                CrearMapa();
                Actualizar();
            }
        }

        // Botones
        private void btnIniciarAutomatico_Click(object sender, EventArgs e)
        {
            if (juegoTerminado) return;

            timer.Start();
            ActivarBotonesEjecucion();
        }

        private void btnPausar_Click(object sender, EventArgs e)
        {
            timer.Stop();
            ActivarBotonesPausa();
        }

        private void btnPaso_Click(object sender, EventArgs e)
        {
            if (juegoTerminado) return;

            controlador.Paso();
        }

        private void btnDiezPasos_Click(object sender, EventArgs e)
        {
            if (juegoTerminado) return;

            controlador.DiezPasos();
        }
           private void btnCuatroPasos_Click(object sender, EventArgs e) //Recupera 2 para que llame la vista al controlador
        {
            if (juegoTerminado) return;

            controlador.CuatroPasos();
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            timer.Stop();
            juegoTerminado = false;

            controlador.Reiniciar();
            CrearMapa();
            Actualizar();
            ActivarBotonesInicio();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        
        private void menuComoJugar_Click(object sender, EventArgs e)
        {
            MessageBox.Show(@"COMO JUGAR

Objetivo: Observar la evolucion del ecosistema.

Reglas:
• Leones comen gacelas
• Gacelas comen plantas
• Movimiento: una casilla (sin diagonales)
• Muerte: 3 pasos sin comer
• Reproduccion: segun contador de cada especie
• Plantas: se reproducen cada 2 pasos

Ciclo Dia/Noche:
• Dia (2 turnos): animales se mueven, comen y reproducen
• Noche (1 turno): animales solo se reproducen

Cazador:
• Caza gacelas y leones
• Los leones pueden cazarlo
• Se reproduce cada 10 turnos

Fin: Tablero vacio o lleno de plantas", "Como jugar", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void menuDiaNoche_Click(object sender, EventArgs e)
        {
            menuComoJugar_Click(sender, e);
        }

        private void menuCazador_Click(object sender, EventArgs e)
        {
            menuComoJugar_Click(sender, e);
        }

        private void menuAcercaDe_Click(object sender, EventArgs e)
        {
            MessageBox.Show(@"Simulador de Safari

Creado por Jorge Munoz
5 de diciembre de 2025

Version 1.0

Aplicacion desarrollada con el patron MVC
utilizando Windows Forms y .NET 8.", "Acerca de", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Estados de botones
        private void ActivarBotonesInicio()
        {
            btnIniciarAutomatico.Enabled = true;
            btnIniciarAutomatico.Text = " Iniciar Automatico";
            btnPausar.Enabled = false;
            btnPaso.Enabled = true;
            btnDiezPasos.Enabled = true;
            btnCuatroPasos.Enabled = true; //Recupera 2 para que se pueda ejecuttar

            btnReiniciar.Enabled = true;
        }

        private void ActivarBotonesEjecucion()
        {
            btnIniciarAutomatico.Enabled = false;
            btnPausar.Enabled = true;
            btnPaso.Enabled = false;
            btnDiezPasos.Enabled = false;
            btnCuatroPasos.Enabled = false; //Recupera 2 Para que no se pueda dar

            btnReiniciar.Enabled = false;
        }

        private void ActivarBotonesPausa()
        {
            btnIniciarAutomatico.Enabled = true;
            btnIniciarAutomatico.Text = "▶ Reanudar";
            btnPausar.Enabled = false;
            btnPaso.Enabled = true;
            btnDiezPasos.Enabled = true;
            btnCuatroPasos.Enabled = true;

            btnReiniciar.Enabled = true;
        }

        private void ActivarBotonesFinJuego()
        {
            btnIniciarAutomatico.Enabled = false;
            btnPausar.Enabled = false;
            btnPaso.Enabled = false;
            btnDiezPasos.Enabled = false;
            btnCuatroPasos.Enabled = false; //Recupera 2 para que cuando finalice la simulacion no le puedas dar

            btnReiniciar.Enabled = true;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            timer?.Stop();
            timer?.Dispose();
            imgPlanta?.Dispose();
            imgGacela?.Dispose();
            imgLeon?.Dispose();
            imgCazador?.Dispose();
            imgVacia?.Dispose();
            imgElefante?.Dispose();//Recupera 1 aqui se libera

        }
    }
}
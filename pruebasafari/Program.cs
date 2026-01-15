using pruebasafari.Controller;
using pruebasafari.View;
using System;
using System.Windows.Forms;

namespace pruebasafari
{
    /// <summary>
    /// Clase principal que inicia la aplicación.
    /// </summary>
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal de la aplicación. 
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            SafariController controlador = new SafariController();
            MainForm vista = new MainForm(controlador);

            controlador.Inicializar(8, 8);

            Application.Run(vista);
        }
    }
}
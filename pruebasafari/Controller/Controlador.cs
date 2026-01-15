using pruebasafari.Model;
using System;

namespace pruebasafari.Controller
{
    /// <summary>
    /// Controlador simple que conecta la Vista con el Modelo.
    /// </summary>
    public class SafariController
    {
        private Safari safari;
        private int anchoInicial;
        private int altoInicial;

        public event EventHandler MapaActualizado;
        public event EventHandler<string> JuegoTerminado;

        public Safari Safari => safari;

        public void Inicializar(int ancho, int alto)
        {
            anchoInicial = ancho;
            altoInicial = alto;

            safari = new Safari(ancho, alto);
            safari.MapaActualizado += (s, e) => OnMapaActualizado();
            safari.PoblarSafari();
        }

        public void Reiniciar()
        {
            safari = new Safari(anchoInicial, altoInicial);
            safari.MapaActualizado += (s, e) => OnMapaActualizado();
            safari.PoblarSafari();
            MapaActualizado?.Invoke(this, EventArgs.Empty);
        }

        public void Paso()
        {
            if (safari == null) return;

            safari.Paso();
        }

        public void DiezPasos()
        {
            if (safari == null) return;

            for (int i = 0; i < 10; i++)
            {
                if (VerificarFinJuego()) break;
                safari.Paso();
            }
        }
        public void CuatroPasos() /*Recupera 2 aqui hago la funcionalidad del boton se que no lo hiciste con un for pusiste algo de n 
            no me acuerdo exactamente el que*/
        {
            if (safari == null) return;

            for (int i = 0; i < 4; i++)
            {
                if (VerificarFinJuego()) break;
                safari.Paso();
            }
        }

        private void OnMapaActualizado()
        {
            if (VerificarFinJuego())
            {
                return; // El evento JuegoTerminado ya se disparo
            }
            MapaActualizado?.Invoke(this, EventArgs.Empty);
        }

        private bool VerificarFinJuego()
        {
            if (safari == null) return false;

            int plantas = 0;
            int animales = 0;
            int totalCeldas = safari.Ancho * safari.Alto;

            for (int x = 0; x < safari.Ancho; x++)
            {
                for (int y = 0; y < safari.Alto; y++)
                {
                    Ser ser = safari.ObtenerSer(x, y);
                    if (ser != null && ser.EstaVivo)
                    {
                        if (ser is Planta)
                            plantas++;
                        else
                            animales++;
                    }
                }
            }

            // Verificar si todas las casillas tienen plantas
            if (plantas == totalCeldas)
            {
                JuegoTerminado?.Invoke(this, "¡Las plantas han conquistado todo el safari! 🌿");
                return true;
            }

            // Verificar si no quedan seres vivos
            if (plantas == 0 && animales == 0)
            {
                JuegoTerminado?.Invoke(this, "¡Todos los seres se han extinguido! 💀");
                return true;
            }

            return false;
        }

        public string ObtenerSimbolo(int x, int y)
        {
            if (safari == null) return "·";
            Ser ser = safari.ObtenerSer(x, y);
            return (ser != null && ser.EstaVivo) ? ser.ObtenerSimbolo() : "·";
        }

        public string ObtenerEstadisticas()
        {
            return safari?.ObtenerEstadisticas() ?? "";
        }

        public string ObtenerMomento()
        {
            return safari == null ? "---" : (safari.EsDia ? "DIA" : "NOCHE");
        }

        public int ObtenerTurno()
        {
            return safari?.TurnoActual ?? 0;
        }
    

        public bool EsDia()
        {
            return safari?.EsDia ?? true;
        }

        public int ObtenerAncho()
        {
            return safari?.Ancho ?? 0;
        }

        public int ObtenerAlto()
        {
            return safari?.Alto ?? 0;
        }

        public int ObtenerVidasContraCazador()
        {
            //Recupera 3 nos devuelve el total de vidas 
            return safari?.VidasContraCazador ?? 0;
        }
    }
}
using pruebasafari.Model;

namespace pruebasafari.Model
{
    /// <summary>
    /// Representa una planta en el safari.
    /// Las plantas se reproducen cada 2 turnos y no se mueven.
    /// </summary>
    public class Planta : Ser
    {
        /// <summary>
        /// Constructor que crea una planta en la posicion especificada.
        /// </summary>
        public Planta(int x, int y) : base(x, y)
        {
        }

        /// <summary>
        /// Las plantas se reproducen cada 2 turnos.
        /// </summary>
        public override int TurnosParaReproduccion()
        {
            return 2;
        }

        /// <summary>
        /// Ejecuta el turno de la planta: solo se reproduce. 
        /// </summary>
        public override void EjecutarTurno(Safari safari, bool esDia)
        {
            if (!EstaVivo) return;

            TurnosDesdeReproduccion++;
            if (TurnosDesdeReproduccion >= TurnosParaReproduccion())
            {
                Reproducirse(safari);
                TurnosDesdeReproduccion = 0;
            }
        }

        /// <summary>
        /// Intenta reproducirse creando una nueva planta en una celda adyacente vacia.
        /// </summary>
        private void Reproducirse(Safari safari)
        {
            int[] dx = { -1, 1, 0, 0 };
            int[] dy = { 0, 0, -1, 1 };

            for (int i = 0; i < 4; i++)
            {
                int nuevoX = PosicionX + dx[i];
                int nuevoY = PosicionY + dy[i];

                if (safari.EsPosicionValida(nuevoX, nuevoY) && safari.ObtenerSer(nuevoX, nuevoY) == null)
                {
                    Planta nuevaPlanta = new Planta(nuevoX, nuevoY);
                    safari.AgregarSer(nuevaPlanta, nuevoX, nuevoY);
                    return;
                }
            }
        }

        /// <summary>
        /// Simbolo que representa a la planta en el mapa.  
        /// </summary>
        public override string ObtenerSimbolo()
        {
            return "P";
        }

        /// <summary>
        /// Representacion en texto de la planta.
        /// </summary>
        public override string ToString()
        {
            return "Planta";
        }
    }
}
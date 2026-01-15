using System;

namespace pruebasafari.Model
{
    /// <summary>
    /// Clase base abstracta que representa cualquier ser vivo en el safari.
    /// </summary>
    public abstract class Ser
    {
        /// <summary>
        /// Posición X en la matriz del safari.
        /// </summary>
        public int PosicionX { get; set; }

        /// <summary>
        /// Posición Y en la matriz del safari.
        /// </summary>
        public int PosicionY { get; set; }

        /// <summary>
        /// Indica si el ser esta vivo. 
        /// </summary>
        public bool EstaVivo { get; set; }

        /// <summary>
        /// Contador de turnos desde la ultima reproduccion.
        /// </summary>
        public int TurnosDesdeReproduccion { get; set; }

        /// <summary>
        /// Constructor base que inicializa un ser en una posicion especifica.
        /// </summary>
        public Ser(int x, int y)
        {
            PosicionX = x;
            PosicionY = y;
            EstaVivo = true;
            TurnosDesdeReproduccion = 0;
        }

        /// <summary>
        /// Metodo abstracto para ejecutar el turno del ser.
        /// </summary>
        public abstract void EjecutarTurno(Safari safari, bool esDia);

        /// <summary>
        /// Metodo abstracto que indica cuantos turnos necesita para reproducirse.
        /// </summary>
        public abstract int TurnosParaReproduccion();

        /// <summary>
        /// Metodo abstracto para obtener el simbolo que representa al ser.
        /// </summary>
        public abstract string ObtenerSimbolo();
    }
}
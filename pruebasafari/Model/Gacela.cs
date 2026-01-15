using pruebasafari.Model;

namespace pruebasafari.Model
{
    /// <summary>
    /// Representa una gacela (herbivoro que come plantas).
    /// Se reproduce cada 4 turnos y muere tras 3 turnos sin comer.
    /// </summary>
    public class Gacela : Herbivoro
    {
        /// <summary>
        /// Constructor que crea una gacela en la posicion especificada.
        /// </summary>
        public Gacela(int x, int y) : base(x, y)
        {
        }

        /// <summary>
        /// Las gacelas se reproducen cada 4 turnos.
        /// </summary>
        public override int TurnosParaReproduccion()
        {
            return 4;
        }

        /// <summary>
        /// Las gacelas mueren tras 3 turnos sin comer.
        /// </summary>
        public override int TurnosMaximosSinComer()
        {
            return 3;
        }

        /// <summary>
        /// Crea una nueva gacela (cria). 
        /// </summary>
        protected override Animal CrearCria(int x, int y)
        {
            return new Gacela(x, y);
        }

        /// <summary>
        /// Simbolo que representa a la gacela en el mapa.
        /// </summary>
        public override string ObtenerSimbolo()
        {
            return "G";
        }

        /// <summary>
        /// Representacion en texto de la gacela.
        /// </summary>
        public override string ToString()
        {
            return "Gacela";
        }
    }
}
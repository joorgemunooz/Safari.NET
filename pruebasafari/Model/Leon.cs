using pruebasafari.Model;

namespace pruebasafari.Model
{
    /// <summary>
    /// Leon: carnivoro que caza gacelas y cazadores.
    /// Reproduccion: cada 6 turnos | Muere: tras 3 turnos sin comer.
    /// </summary>
    public class Leon : Carnivoro
    {
        /// <summary>
        /// Constructor que crea un leon en la posicion especificada.
        /// </summary>
        public Leon(int x, int y) : base(x, y) { }

        /// <summary>
        /// Los leones se reproducen cada 6 turnos.
        /// </summary>
        public override int TurnosParaReproduccion() => 6;

        /// <summary>
        /// Los leones mueren tras 3 turnos sin comer.
        /// </summary>
        public override int TurnosMaximosSinComer() => 3;

        /// <summary>
        /// Los leones pueden comer gacelas y cazadores.
        /// </summary>
        protected override bool EsPresa(Ser objetivo) =>
            objetivo is Gacela or Cazador or Elefante; //Recupera 1 Aqui añado al elefante para que sea comida del leon tambien 

        /// <summary>
        /// Crea un nuevo leon (cria).
        /// </summary>
        protected override Animal CrearCria(int x, int y) => new Leon(x, y);

        /// <summary>
        /// Simbolo que representa al leon en el mapa.
        /// </summary>
        public override string ObtenerSimbolo() => "L";

        /// <summary>
        /// Representacion en texto del leon.
        /// </summary>
        public override string ToString() => "Leon";
    }
}
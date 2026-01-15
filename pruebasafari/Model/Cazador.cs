using pruebasafari.Model;

namespace pruebasafari.Model
{
    /// <summary>
    /// Cazador: depredador tope que caza gacelas y leones.
    /// Reproduccion: cada 10 turnos Muere: tras 6 turnos sin comer.
    /// </summary>
    public class Cazador : Carnivoro
    {
        public Cazador(int x, int y) : base(x, y) { }

        public override int TurnosParaReproduccion() => 10;
        public override int TurnosMaximosSinComer() => 6;

        protected override bool EsPresa(Ser objetivo) =>
            objetivo is Gacela or Leon or Elefante;

        protected override Animal CrearCria(int x, int y) => new Cazador(x, y);
        public override string ObtenerSimbolo() => "C";
        public override string ToString() => "Cazador";
    }
}
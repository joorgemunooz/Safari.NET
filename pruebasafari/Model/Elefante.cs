
//Recupera 1, basicamente es un copia y pega de Gacela

namespace pruebasafari.Model
{
    public class Elefante: Herbivoro
    {
        public Elefante(int x, int y) : base(x, y)
        {
        }
        public override int TurnosParaReproduccion()
        {
            return 10;
            
        }
        public override int TurnosMaximosSinComer()
        {
            return 3;

        }
        protected override Animal CrearCria(int x, int y)
        {
            return new Elefante(x, y);
        }
        public override string ObtenerSimbolo()
        {
            return "E";
        }
        public override string ToString()
        {
            return "Elefante";
        }


    }
}

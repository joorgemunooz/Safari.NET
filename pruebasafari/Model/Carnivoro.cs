using pruebasafari.Model;


namespace pruebasafari.Model
{
    /// <summary>
    /// Clase abstracta base para carnivoros (leones y cazadores).
    /// Define comportamiento comun de carnivoros que cazan otros animales.
    /// </summary>
    public abstract class Carnivoro : Animal
    {
        protected Carnivoro(int x, int y) : base(x, y)
        {
        }

        /// <summary>
        /// Los carnivoros pueden comer gacelas y, dependiendo del tipo, otros carnivoros.
        /// </summary>
        protected override bool PuedeComer(Ser objetivo)
        {
            return objetivo.EstaVivo && EsPresa(objetivo);
        }

        /// <summary>
        /// Define que tipos de seres son presas validas para este carnivoro.
        /// </summary>
        protected abstract bool EsPresa(Ser objetivo);
    }
}
using pruebasafari.Model;
using System.Numerics;

namespace pruebasafari.Model
{
    /// <summary>
    /// Clase abstracta que representa a los animales herbivoros. 
    /// Los herbivoros solo pueden comer plantas.
    /// </summary>
    public abstract class Herbivoro : Animal
    {
        /// <summary>
        /// Constructor que inicializa un herbivoro en una posicion.
        /// </summary>
        public Herbivoro(int x, int y) : base(x, y)
        {
        }

        /// <summary>
        /// Los herbivoros solo pueden comer plantas.
        /// </summary>
        protected override bool PuedeComer(Ser objetivo)
        {
            return objetivo is Planta && objetivo.EstaVivo;
        }
    }
}
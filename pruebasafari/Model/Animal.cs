using pruebasafari.Model;
using System;

namespace pruebasafari.Model
{
    /// <summary>
    /// Clase abstracta que representa a todos los animales del safari.
    /// Hereda de Ser y anade funcionalidad comun a todos los animales.
    /// </summary>
    public abstract class Animal : Ser
    {
        /// <summary>
        /// Contador de turnos sin comer.
        /// </summary>
        public int TurnosSinComer { get; set; }

        //Recupera 3 son las vidas restantes contra un cazador, lo inicializare con 2
        public int VidasContraCazador { get; set; }

        /// <summary>
        /// Numero maximo de turnos que puede estar sin comer antes de morir.
        /// </summary>
        public abstract int TurnosMaximosSinComer();
        

        /// <summary>
        /// Constructor que inicializa un animal en una posicion.  
        /// </summary>
        public Animal(int x, int y) : base(x, y)
        {
            TurnosSinComer = 0;
            VidasContraCazador = 2; //Recupera 3 aqui lo inicializo con 2
        }

        /// <summary>
        /// Ejecuta el turno del animal: verifica hambre, come, se mueve, se reproduce. 
        /// </summary>
        public override void EjecutarTurno(Safari safari, bool esDia)
        {
            if (!EstaVivo) return;

            // Durante el DIA: come, caza y se mueve
            if (esDia)
            {
                // Buscar comida alrededor
                bool comio = BuscarYComer(safari);

                if (comio)
                {
                    // Si comio, ya se movio a esa casilla, resetear contador
                    TurnosSinComer = 0;
                }
                else
                {
                    // Si no comio, incrementar contador y moverse aleatoriamente
                    TurnosSinComer++;
                    MoverseAleatoriamente(safari);
                }

                // Verificar si muere de hambre
                if (TurnosSinComer >= TurnosMaximosSinComer())
                {
                    EstaVivo = false;
                    return;
                }
            }
            // Durante la NOCHE: los animales duermen (no comen, no cazan, no se mueven)
            // Solo pueden reproducirse y morir de hambre

            // Reproduccion (ocurre tanto de dia como de noche)
            TurnosDesdeReproduccion++;
            if (TurnosDesdeReproduccion >= TurnosParaReproduccion())
            {
                Reproducirse(safari);
                TurnosDesdeReproduccion = 0;
            }
        }

        /// <summary>
        /// Busca comida en las celdas adyacentes y la come si es posible.
        /// Cuando come, se mueve a esa casilla.
        /// </summary>
        protected bool BuscarYComer(Safari safari)
        {
            // Direcciones: arriba, abajo, izquierda, derecha
            int[] dx = { -1, 1, 0, 0 };
            int[] dy = { 0, 0, -1, 1 };

            for (int i = 0; i < 4; i++)
            {
                int nuevoX = PosicionX + dx[i];
                int nuevoY = PosicionY + dy[i];

                if (safari.EsPosicionValida(nuevoX, nuevoY))
                {
                    Ser objetivo = safari.ObtenerSer(nuevoX, nuevoY);
                    if (objetivo != null && PuedeComer(objetivo))
                    {
                        //Recupera 3 ver  si el depredador es un cazador
                        if (this is Cazador && objetivo is Animal animalObjetivo)
                        {
                            //Recupera 3 quitarle una vida al animal que hemos cazado
                            animalObjetivo.VidasContraCazador--;
                            
                            //Recupera 3 solo muere si ya no tiene vidas
                            if (animalObjetivo.VidasContraCazador <= 0)
                            {
                                objetivo.EstaVivo = false;
                                // Recupera 3 mover al cazador a la posicion de la presa
                                safari.MoverSer(this, nuevoX, nuevoY);
                            }
                            /* Recupera 3 Si aun tiene vidas, el cazador come pero la presa no muere ni se mueve, no se como hacerlo si no porquqe se pondria encima, lo que voy a hacer
                             para que se vea un poco mejor  que haya un total de animales y un total de vidas de cazadores para que se vea como van decrementando*/

                            return true;
                        }
                        else
                        {
                            // Comportamiento normal para otros depredadores
                            objetivo.EstaVivo = false;
                            safari.MoverSer(this, nuevoX, nuevoY);
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Mueve el animal a una celda adyacente aleatoria valida.
        /// </summary>
        protected void MoverseAleatoriamente(Safari safari)
        {
            Random random = new Random(Guid.NewGuid().GetHashCode());
            int[] dx = { -1, 1, 0, 0 };
            int[] dy = { 0, 0, -1, 1 };

            // Crear lista de movimientos validos
            System.Collections.Generic.List<int> movimientosValidos = new System.Collections.Generic.List<int>();
            for (int i = 0; i < 4; i++)
            {
                int nuevoX = PosicionX + dx[i];
                int nuevoY = PosicionY + dy[i];

                if (safari.EsPosicionValida(nuevoX, nuevoY) && safari.ObtenerSer(nuevoX, nuevoY) == null)
                {
                    movimientosValidos.Add(i);
                }
            }

            // Si hay movimientos validos, elegir uno al azar
            if (movimientosValidos.Count > 0)
            {
                int direccion = movimientosValidos[random.Next(movimientosValidos.Count)];
                int nuevoX = PosicionX + dx[direccion];
                int nuevoY = PosicionY + dy[direccion];
                safari.MoverSer(this, nuevoX, nuevoY);
            }
        }

        /// <summary>
        /// Intenta reproducirse creando un nuevo animal en una celda adyacente vacia.
        /// </summary>
        protected void Reproducirse(Safari safari)
        {
            int[] dx = { -1, 1, 0, 0 };
            int[] dy = { 0, 0, -1, 1 };

            for (int i = 0; i < 4; i++)
            {
                int nuevoX = PosicionX + dx[i];
                int nuevoY = PosicionY + dy[i];

                if (safari.EsPosicionValida(nuevoX, nuevoY) && safari.ObtenerSer(nuevoX, nuevoY) == null)
                {
                    Ser nuevoSer = CrearCria(nuevoX, nuevoY);
                    safari.AgregarSer(nuevoSer, nuevoX, nuevoY);
                    return;
                }
            }
        }

        /// <summary>
        /// Determina si este animal puede comer a otro ser.
        /// </summary>
        protected abstract bool PuedeComer(Ser objetivo);

        /// <summary>
        /// Crea una nueva instancia del mismo tipo de animal.
        /// </summary>
        protected abstract Animal CrearCria(int x, int y);
    }
}
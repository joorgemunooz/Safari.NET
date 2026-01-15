using pruebasafari.Model;
using System;
using System.Collections.Generic;

namespace pruebasafari.Model
{
    /// <summary>
    /// Clase que representa el ecosistema completo del safari.
    /// Gestiona la matriz de seres, los turnos, el ciclo dia/noche, y los eventos.
    /// </summary>
    public class Safari
    {
        private Ser[,] mapa;
        private int ancho;
        private int alto;
        private int turnoActual;
        private int vidascontracazador;//Recupera 3 igual para que luego se pueda utilizar

        /// <summary>
        /// Evento que se dispara cuando el mapa se actualiza.
        /// </summary>
        public event EventHandler MapaActualizado;

        /// <summary>
        /// Obtiene el ancho del safari.
        /// </summary>
        public int Ancho => ancho;

        /// <summary>
        /// Obtiene el alto del safari.
        /// </summary>
        public int Alto => alto;

        /// <summary>
        /// Obtiene el turno actual.  
        /// </summary>
        public int TurnoActual => turnoActual;

        public int VidasContraCazador => vidascontracazador; //Recupera 3 para que luego se pueda utilizaar

        /// <summary>
        /// Indica si el turno actual es de dia. 
        /// Dia = 2 turnos, Noche = 1 turno (ciclo de 3 turnos).
        /// </summary>
        public bool EsDia
        {
            get
            {
                int posicionEnCiclo = turnoActual % 3;
                return posicionEnCiclo == 0 || posicionEnCiclo == 1;
            }
        }

        /// <summary>
        /// Constructor que inicializa el safari con el tamano especificado. 
        /// </summary>
        public Safari(int ancho, int alto)
        {
            this.ancho = ancho;
            this.alto = alto;
            this.mapa = new Ser[ancho, alto];
            this.turnoActual = 0;
        }

        /// <summary>
        /// Pobla el safari con seres segun los porcentajes especificados.
        /// 35% Plantas, 10% Gacelas, 3% Leones, 3% Cazadores.  
        /// </summary>
        public void PoblarSafari()
        {
            Random random = new Random();
            int totalCeldas = ancho * alto;
            int cantidadPlantas = (int)(totalCeldas * 0.35);
            int cantidadGacelas = (int)(totalCeldas * 0.10);
            int cantidadLeones = (int)(totalCeldas * 0.05);
            int cantidadCazadores = (int)(totalCeldas * 0.03);
            int cantidadElefantes = (int)(totalCeldas * 0.1);


            // Crear lista de todas las posiciones
            List<int[]> posicionesDisponibles = new List<int[]>();
            for (int x = 0; x < ancho; x++)
            {
                for (int y = 0; y < alto; y++)
                {
                    posicionesDisponibles.Add(new int[] { x, y });
                }
            }

            // Mezclar posiciones aleatoriamente
            for (int i = posicionesDisponibles.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                int[] temp = posicionesDisponibles[i];
                posicionesDisponibles[i] = posicionesDisponibles[j];
                posicionesDisponibles[j] = temp;
            }

            int indice = 0;

            // Colocar plantas
            for (int i = 0; i < cantidadPlantas && indice < posicionesDisponibles.Count; i++, indice++)
            {
                int[] pos = posicionesDisponibles[indice];
                mapa[pos[0], pos[1]] = new Planta(pos[0], pos[1]);
            }

            // Colocar gacelas
            for (int i = 0; i < cantidadGacelas && indice < posicionesDisponibles.Count; i++, indice++)
            {
                int[] pos = posicionesDisponibles[indice];
                mapa[pos[0], pos[1]] = new Gacela(pos[0], pos[1]);
            }

            // Colocar leones
            for (int i = 0; i < cantidadLeones && indice < posicionesDisponibles.Count; i++, indice++)
            {
                int[] pos = posicionesDisponibles[indice];
                mapa[pos[0], pos[1]] = new Leon(pos[0], pos[1]);
            }

            // Colocar cazadores
            for (int i = 0; i < cantidadCazadores && indice < posicionesDisponibles.Count; i++, indice++)
            {
                int[] pos = posicionesDisponibles[indice];
                mapa[pos[0], pos[1]] = new Cazador(pos[0], pos[1]);
            }

            //Recupera 1 aqui pongo los elefantes como los otros seres 
            for (int i = 0; i < cantidadElefantes && indice < posicionesDisponibles.Count; i++, indice++)
            {
                int[] pos = posicionesDisponibles[indice];
                mapa[pos[0], pos[1]] = new Elefante(pos[0], pos[1]);
            }
        }

        /// <summary>
        /// Ejecuta un unico turno de la simulacion.
        /// </summary>
        public void Paso()
        {
            turnoActual++;
            bool esDia = EsDia;

            // Crear lista de seres vivos para evitar modificar la coleccion durante la iteracion
            List<Ser> seresVivos = new List<Ser>();
            for (int x = 0; x < ancho; x++)
            {
                for (int y = 0; y < alto; y++)
                {
                    if (mapa[x, y] != null && mapa[x, y].EstaVivo)
                    {
                        seresVivos.Add(mapa[x, y]);
                    }
                }
            }

            // Ejecutar turno para cada ser
            foreach (Ser ser in seresVivos)
            {
                if (ser.EstaVivo)
                {
                    ser.EjecutarTurno(this, esDia);
                }
            }

            // Limpiar seres muertos del mapa
            for (int x = 0; x < ancho; x++)
            {
                for (int y = 0; y < alto; y++)
                {
                    if (mapa[x, y] != null && !mapa[x, y].EstaVivo)
                    {
                        mapa[x, y] = null;
                    }
                }
            }

            // Notificar que el mapa se actualizo
            MapaActualizado?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Ejecuta 10 turnos consecutivos.
        /// </summary>
        public void DiezPasos()
        {
            for (int i = 0; i < 10; i++)
            {
                Paso();
            }
        }

        /// <summary>
        /// Verifica si una posicion esta dentro de los limites del mapa. 
        /// </summary>
        public bool EsPosicionValida(int x, int y)
        {
            return x >= 0 && x < ancho && y >= 0 && y < alto;
        }

        /// <summary>
        /// Obtiene el ser en una posicion especifica.
        /// </summary>
        public Ser ObtenerSer(int x, int y)
        {
            if (EsPosicionValida(x, y))
            {
                return mapa[x, y];
            }
            return null;
        }

        /// <summary>
        /// Agrega un ser en una posicion especifica.
        /// </summary>
        public void AgregarSer(Ser ser, int x, int y)
        {
            if (EsPosicionValida(x, y) && mapa[x, y] == null)
            {
                mapa[x, y] = ser;
                ser.PosicionX = x;
                ser.PosicionY = y;
            }
        }

        /// <summary>
        /// Mueve un ser de su posicion actual a una nueva posicion.
        /// Permite sobrescribir si el destino esta marcado como muerto (comida).
        /// </summary>
        public void MoverSer(Ser ser, int nuevoX, int nuevoY)
        {
            if (!EsPosicionValida(nuevoX, nuevoY))
                return;

            // Verificar si la posicion esta vacia O tiene un ser muerto (comida)
            Ser destinoActual = mapa[nuevoX, nuevoY];
            bool puedeMoverse = destinoActual == null || !destinoActual.EstaVivo;

            if (puedeMoverse)
            {
                // Limpiar posicion anterior
                mapa[ser.PosicionX, ser.PosicionY] = null;

                // Mover a la nueva posicion (sobrescribe la comida muerta)
                mapa[nuevoX, nuevoY] = ser;
                ser.PosicionX = nuevoX;
                ser.PosicionY = nuevoY;
            }
        }

        /// <summary>
        /// Obtiene estadisticas actuales del safari.
        /// </summary>
        public string ObtenerEstadisticas()
        {
            int plantas = 0, gacelas = 0, leones = 0, cazadores = 0, elefantes = 0, totalVidasContraCazador=0; //Recupera 1 y 3 el contador de elefantes y vidas a 0
            

            for (int x = 0; x < ancho; x++)
            {
                for (int y = 0; y < alto; y++)
                {
                    if (mapa[x, y] != null && mapa[x, y].EstaVivo)
                    {
                        if (mapa[x, y] is Planta) plantas++;
                        else if (mapa[x, y] is Gacela) gacelas++;
                        else if (mapa[x, y] is Leon) leones++;
                        else if (mapa[x, y] is Cazador) cazadores++;
                        else if (mapa[x, y] is Elefante) elefantes++;
                        
                        //Recupera 3 Aqui cuento todos los animales y digo que si no el animal no es cazador pues no se pongan las vidas
                        if (mapa[x, y] is Animal animal && !(animal is Cazador))
                        {
                            totalVidasContraCazador += animal.VidasContraCazador;
                        }
                    }
                }
            }

            //Recupera 3 Actualizamos
            vidascontracazador = totalVidasContraCazador;

            //Recupera 1 Pongo el total de elefantes
            return $"Plantas: {plantas} | Gacelas: {gacelas} | Leones: {leones} | Cazadores: {cazadores} | Elefantes:{elefantes} | VidasCazador {totalVidasContraCazador}";//Recupera 3 añado para que se vean
        }
    }
}
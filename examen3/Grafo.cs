using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace examen3
{
    internal class Grafo
    {

        private static readonly Dictionary<string, string> NombresLargos = new Dictionary<string, string>
        {
            {"A", "Biblioteca Central"},
            {"B", "Cafetería"},
            {"C", "Laboratorio de Cómputo"},
            {"D", "Rectoría"},
            {"E", "Gimnasio"},
            {"F", "Aulas Generales"},
            {"G", "Estacionamiento"}
        };


        public List<Edificio> Nodos { get; set; }

        public Grafo()
        {
            Nodos = new List<Edificio>();
        }

        /// <summary>
        /// Agrega un edificio a partir de su clave (A, B, C...).
        /// El nombre largo se asigna automáticamente según la tabla del campus.
        /// </summary>
        public void AgregarEdificio(string id)
        {
            if (Nodos.Find(e => e.Id == id) == null)
            {
                if (!NombresLargos.ContainsKey(id))
                    throw new ArgumentException($"Clave de edificio desconocida: {id}");

                string nombreLargo = NombresLargos[id];
                Nodos.Add(new Edificio(id, nombreLargo));
            }
        }

        public void AgregarCamino(string idOrigen, string idDestino, int distancia)
        {
            Edificio nodoOrigen = Nodos.Find(e => e.Id == idOrigen);
            Edificio nodoDestino = Nodos.Find(e => e.Id == idDestino);

            if (nodoOrigen != null && nodoDestino != null)
            {
                if (nodoOrigen.ListaAdyacencia.Find(c => c.Destino == nodoDestino) == null)
                {
                    nodoOrigen.ListaAdyacencia.Add(new Camino(nodoDestino, distancia));
                    nodoDestino.ListaAdyacencia.Add(new Camino(nodoOrigen, distancia));
                }
            }
            else
            {
                throw new Exception($"Error: '{idOrigen}' o '{idDestino}' no existen.");
            }
        }

        /// <summary>
        /// Tarea 1: Imprime la lista de adyacencia usando la jerarquía pura del objeto.
        /// </summary>
        public string MostrarGrafo()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== MAPA DEL CAMPUS ===");

            foreach (Edificio nodo in Nodos)
            {
                // Usa el ToString() del Edificio: "Biblioteca Central (A):"
                sb.Append($"{nodo}:");

                foreach (Camino camino in nodo.ListaAdyacencia)
                {
                    // Cada camino conoce a su Edificio Destino y su distancia
                    sb.Append($" -> {camino.Destino} [{camino.Distancia}m]");
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }


        /// <summary>
        /// Tarea 2: Realiza un recorrido en amplitud (BFS) agrupando los edificios por niveles de saltos.
        /// </summary>
        public string RecorridoBFS(string idInicio)
        {
            // 1. Construir diccionario para acceder a los objetos por ID
            Dictionary<string, Edificio> mapa = Nodos.ToDictionary(e => e.Id, e => e);

            if (!mapa.ContainsKey(idInicio))
                return $"Error: El edificio con ID '{idInicio}' no existe.";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"=== RECORRIDO BFS desde: {mapa[idInicio]} ===");
            sb.AppendLine();

            Queue<string> cola = new Queue<string>();   // ← Ahora es Queue<string>
            HashSet<string> visitados = new HashSet<string>();

            cola.Enqueue(idInicio);
            visitados.Add(idInicio);

            int nivel = 0, total = 0;

            while (cola.Count > 0)
            {
                int enNivel = cola.Count;
                List<string> nombresNivel = new List<string>();

                for (int i = 0; i < enNivel; i++)
                {
                    string idActual = cola.Dequeue();
                    Edificio actual = mapa[idActual];   // Obtenemos el objeto desde el diccionario
                    nombresNivel.Add(actual.ToString());
                    total++;

                    foreach (Camino camino in actual.ListaAdyacencia)
                    {
                        if (!visitados.Contains(camino.Destino.Id))
                        {
                            visitados.Add(camino.Destino.Id);
                            cola.Enqueue(camino.Destino.Id);   // Encolamos el string ID
                        }
                    }
                }

                sb.AppendLine($"Nivel {nivel}: {string.Join(" | ", nombresNivel)}");
                sb.AppendLine();
                nivel++;
            }

            sb.AppendLine($"Total de edificios visitados: {total}");
            return sb.ToString();

        }

        /// <summary>
        /// Tarea 3: Realiza una búsqueda en profundidad (DFS) utilizando un Stack.
        /// </summary>
        public string RecorridoDFS(string idInicio, string idDestino)
        {
            Dictionary<string, Edificio> mapa = Nodos.ToDictionary(e => e.Id, e => e);

            if (!mapa.ContainsKey(idInicio) || !mapa.ContainsKey(idDestino))
                return "Error: Uno de los edificios no existe.";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"=== RECORRIDO DFS: {mapa[idInicio]} --> {mapa[idDestino]} ===");
            sb.AppendLine();

            Stack<string> pila = new Stack<string>();
            HashSet<string> visitados = new HashSet<string>();
            Dictionary<string, string> padres = new Dictionary<string, string>();

            pila.Push(idInicio);
            visitados.Add(idInicio);
            bool encontrado = false;

            while (pila.Count > 0)
            {
                string idActual = pila.Pop();
                Edificio actual = mapa[idActual];
                sb.AppendLine($"Visitando: {actual}");

                if (idActual == idDestino)
                {
                    encontrado = true;
                    break;
                }

                foreach (Camino camino in actual.ListaAdyacencia)
                {
                    if (!visitados.Contains(camino.Destino.Id))
                    {
                        visitados.Add(camino.Destino.Id);
                        padres[camino.Destino.Id] = idActual;
                        pila.Push(camino.Destino.Id);
                    }
                }
            }

            sb.AppendLine(); // Línea en blanco de separación

            if (encontrado)
            {
                // Reconstruir ruta desde destino hasta inicio usando el diccionario padres
                List<string> ruta = new List<string>();
                string paso = idDestino;
                while (paso != idInicio)
                {
                    ruta.Add(paso);
                    paso = padres[paso];
                }
                ruta.Add(idInicio);
                ruta.Reverse();

                string caminoFinal = string.Join(" -> ", ruta);
                sb.AppendLine($"✔ Camino encontrado: {caminoFinal}");
            }
            else
            {
                sb.AppendLine($"✘ No se encontró un camino disponible entre {idInicio} y {idDestino}.");
            }

            return sb.ToString();
        }

        public Dictionary<string, int> ObtenerVecinos(string edificio)
        {
            Dictionary<string, int> vecinos = new Dictionary<string, int>();
            Edificio nodo = Nodos.Find(e => e.Id == edificio);
            if (nodo != null)
            {
                foreach (Camino camino in nodo.ListaAdyacencia)
                {
                    vecinos.Add(camino.Destino.Id, camino.Distancia);
                }
            }
            return vecinos;
        }
    }
}
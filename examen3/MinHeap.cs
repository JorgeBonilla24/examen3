using System;
using System.Collections.Generic;
using System.Text;

namespace examen3
{
    internal class MinHeap
    {
        // Uso de Tupla (Tuple) en lugar de una clase externa 'Ruta'
        private List<(string Edificio, int Distancia)> heap;

        public MinHeap()
        {
            heap = new List<(string Edificio, int Distancia)>();
        }

        // Verificar si está vacía
        public bool EstaVacio()
        {
            return heap.Count == 0;
        }

        // Insertar ruta utilizando tuplas
        public void Insertar(string edificio, int distancia)
        {
            heap.Add((edificio, distancia));

            int indice = heap.Count - 1;

            // Subir el nodo (Heapify Up)
            while (indice > 0)
            {
                int padre = (indice - 1) / 2;
                if (heap[indice].Distancia < heap[padre].Distancia)
                {
                    var temp = heap[indice];
                    heap[indice] = heap[padre];
                    heap[padre] = temp;

                    indice = padre;
                }
                else
                {
                    break;
                }
            }
        }

        // Extraer mínimo
        public (string Edificio, int Distancia) ExtraerMinimo()
        {
            if (EstaVacio())
            {
                throw new InvalidOperationException("El heap está vacío.");
            }

            var minimo = heap[0];

            heap[0] = heap[heap.Count - 1];
            heap.RemoveAt(heap.Count - 1);

            int indice = 0;

            // Bajar nodo (Heapify Down)
            while (true)
            {
                int izquierdo = indice * 2 + 1;
                int derecho = indice * 2 + 2;
                int menor = indice;

                if (izquierdo < heap.Count && heap[izquierdo].Distancia < heap[menor].Distancia)
                {
                    menor = izquierdo;
                }

                if (derecho < heap.Count && heap[derecho].Distancia < heap[menor].Distancia)
                {
                    menor = derecho;
                }

                if (menor != indice)
                {
                    var temp = heap[indice];
                    heap[indice] = heap[menor];
                    heap[menor] = temp;

                    indice = menor;
                }
                else
                {
                    break;
                }
            }
            return minimo;
        }

        // Extrae e imprime simulando la consola de la imagen (retorna el string para el RichTextBox)
        public string MostrarRutasOrdenadas()
        {
            StringBuilder sb = new StringBuilder();
            int totalRutas = heap.Count;

            sb.AppendLine("----------------------------------------------------");

            int contador = 1;
            while (!EstaVacio())
            {
                var r = ExtraerMinimo();

                // Formato alineado:
                // {0,2}  -> Alinea el número a la derecha en 2 caracteres
                // {1,-30}-> Alinea el texto del edificio a la izquierda en 30 caracteres
                // {2,4}  -> Alinea los metros a la derecha en 4 caracteres
                sb.AppendLine(string.Format("  {0,2}°  {1,-30} {2,4} metros", contador, r.Edificio, r.Distancia));

                contador++;
            }

            sb.AppendLine("----------------------------------------------------");
            sb.AppendLine($"\nTotal de rutas: {totalRutas}\n");
            sb.AppendLine("Estado interno del heap (arreglo):");
            sb.AppendLine("[] (Vacío tras la extracción)");

            return sb.ToString();
        }
    }
}
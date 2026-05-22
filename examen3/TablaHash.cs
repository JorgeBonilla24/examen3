using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examen3
{
    internal class TablaHash
    {
        private Dictionary<string, int> visitas;

        public TablaHash()
        {
            visitas = new Dictionary<string, int>();
        }

        // Registrar una visita 
        public void RegistrarVisita(string edificio)
        {
            if (visitas.ContainsKey(edificio))
            {
                visitas[edificio]++;
            }
            else
            {
                visitas[edificio] = 1;
            }
        }

        //Mostrar estadisticas
        public string MostrarEstadisticas()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("=== ESTADÍSTICAS DE VISITAS ===");
            sb.AppendLine();

            var ordenado = visitas.OrderByDescending(x => x.Value);

            foreach (var item in ordenado)
            {
                // Crear barras visuales
                string barras = new string('█', item.Value);

                sb.AppendLine($"{item.Key} : {barras} {item.Value} visitas");
            }

            sb.AppendLine();

            return sb.ToString();
        }

        //Obtener edificio mas visitado
        public string EdificioMasVisitado()
        {
            var mayor = visitas.OrderByDescending(x => x.Value).First();
            return mayor.Key + "con" + mayor.Value + " visitas ";
        }

        public bool HayVisitas()
        {
            return visitas.Count > 0;
        }

    }
}
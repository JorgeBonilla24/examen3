using System;
using System.Collections.Generic;

namespace examen3
{
    internal class Edificio
    {
        public string Id { get; set; }          // Guardará "A", "B", "C"...
        public string NombreLargo { get; set; } // Guardará "Biblioteca Central", "Cafetería"...
        public List<Camino> ListaAdyacencia { get; set; }

        public Edificio(string id, string nombreLargo)
        {
            this.Id = id;
            this.NombreLargo = nombreLargo;
            this.ListaAdyacencia = new List<Camino>();
        }

        public override string ToString()
        {
            return $"{NombreLargo} ({Id})";
        }
    }
}
using System;
using System.Collections.Generic;

namespace examen3
{
    internal class Camino
    {
        public Edificio Destino { get; set; }
        public int Distancia { get; set; }

        public Camino(Edificio destino, int distancia)
        {
            this.Destino = destino;
            this.Distancia = distancia;
        }
    }
}
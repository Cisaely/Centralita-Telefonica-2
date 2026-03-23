using System;

namespace CentralitaApp
{
    public abstract class LLamada
    {
        // Atributos protegidos para permitir el acceso a clases derivadas
        protected string numOrigen;
        protected string numDestino;
        protected double duracion;

        // Propiedades Públicas (Convención C#)
        public string NumOrigen => numOrigen;
        public string NumDestino => numDestino;
        public double Duracion => duracion;

        // Constructor
        public LLamada(string numOrigen, string numDestino, double duracion)
        {
            this.numOrigen = numOrigen;
            this.numDestino = numDestino;
            this.duracion = duracion;
        }

        // Método abstracto para el cálculo del precio (Rigor ingenieril: se implementará en clases hijas)
        // Nota: En producción usaríamos decimal, aquí seguimos el diagrama UML con double pero con lógica de negocio clara.
        public abstract double CalcularPrecio();

        public override string ToString()
        {
            return $"Origen: {NumOrigen} | Destino: {NumDestino} | Duración: {Duracion}s";
        }
    }
}

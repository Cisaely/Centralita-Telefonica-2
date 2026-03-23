using System;

namespace CentralitaApp
{
    public class LLamadaLocal : LLamada
    {
        // Atributo específico definido en el UML
        private double precio = 0.15; // 15 céntimos el segundo

        public LLamadaLocal(string numOrigen, string numDestino, double duracion) 
            : base(numOrigen, numDestino, duracion)
        {
        }

        // Implementación del cálculo del precio para llamadas locales
        public override double CalcularPrecio()
        {
            return duracion * precio;
        }

        public override string ToString()
        {
            return base.ToString() + $" | Tipo: Local | Coste: {CalcularPrecio():C2}";
        }
    }
}

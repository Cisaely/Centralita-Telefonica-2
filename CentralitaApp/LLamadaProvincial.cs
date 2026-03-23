using System;

namespace CentralitaApp
{
    public enum Franja
    {
        Franja1 = 1,
        Franja2 = 2,
        Franja3 = 3
    }

    public class LLamadaProvincial : LLamada
    {
        // Atributos de precios según franja (UML)
        private double precio1 = 0.20;
        private double precio2 = 0.25;
        private double precio3 = 0.30;
        private Franja franja;

        public LLamadaProvincial(string numOrigen, string numDestino, double duracion, Franja franja) 
            : base(numOrigen, numDestino, duracion)
        {
            this.franja = franja;
        }

        // Firma del constructor alternativa para usar int si se prefiere (como sugiere el UML)
        public LLamadaProvincial(string numOrigen, string numDestino, double duracion, int franjaInt) 
            : this(numOrigen, numDestino, duracion, (Franja)franjaInt)
        {
        }

        public override double CalcularPrecio()
        {
            switch (franja)
            {
                case Franja.Franja1:
                    return duracion * precio1;
                case Franja.Franja2:
                    return duracion * precio2;
                case Franja.Franja3:
                    return duracion * precio3;
                default:
                    return 0;
            }
        }

        public override string ToString()
        {
            return base.ToString() + $" | Tipo: Provincial | Franja: {franja} | Coste: {CalcularPrecio():C2}";
        }
    }
}

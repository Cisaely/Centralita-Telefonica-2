using System;
using System.Collections.Generic;

namespace CentralitaApp
{
    public class Centralita
    {
        // Campos para el informe (UML)
        private int cont = 0;
        private double acum = 0;
        
        // Lista interna para mantener el registro de llamadas (Buena práctica de diseño)
        private List<LLamada> listaLlamadas = new List<LLamada>();

        public int GetTotalLlamadas() => cont;
        public double GetTotalFacturado() => acum;

        public void RegistrarLlamada(LLamada llamada)
        {
            // Validar entrada (Rigor ingenieril)
            if (llamada == null) return;

            // Registrar la llamada en la lista
            listaLlamadas.Add(llamada);

            // Actualizar contadores y acumuladores
            cont++;
            double precio = llamada.CalcularPrecio();
            acum += precio;

            // Feedback visual (Opcional según enunciado)
            Console.WriteLine($"[Registro] {llamada}");
        }

        public void MostrarInforme()
        {
            Console.WriteLine("\n" + new string('=', 40));
            Console.WriteLine("INFORME DE CENTRALITA");
            Console.WriteLine(new string('=', 40));
            Console.WriteLine($"Número total de llamadas: {GetTotalLlamadas()}");
            Console.WriteLine($"Facturación total: {GetTotalFacturado():C2}");
            Console.WriteLine(new string('=', 40));
        }
    }
}

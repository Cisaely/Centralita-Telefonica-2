using System;

namespace CentralitaApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sistema de Control de Llamadas - Centralita v1.0");
            Console.WriteLine(new string('-', 50));

            // 1. Instanciar la centralita
            Centralita miCentralita = new Centralita();

            // 2. Crear y registrar llamadas locales
            LLamada l1 = new LLamadaLocal("912345678", "918765432", 30); // 30s * 0.15 = 4.5
            LLamada l2 = new LLamadaLocal("931234567", "932345678", 45); // 45s * 0.15 = 6.75

            // 3. Crear y registrar llamadas provinciales
            LLamada l3 = new LLamadaProvincial("912345678", "954123456", 100, Franja.Franja1); // 100s * 0.20 = 20.0
            LLamada l4 = new LLamadaProvincial("912345678", "981234567", 60, 2); // 60s * 0.25 = 15.0

            // 4. Proceso de registro (Polimorfismo en acción)
            miCentralita.RegistrarLlamada(l1);
            miCentralita.RegistrarLlamada(l2);
            miCentralita.RegistrarLlamada(l3);
            miCentralita.RegistrarLlamada(l4);

            // 5. Mostrar informe final
            miCentralita.MostrarInforme();

            Console.WriteLine("\nPresione cualquier tecla para salir...");
        }
    }
}

// SISTEMA DE MONITOREO INDUSTRIAL V3
// Revisado por el Ing. Jefe de Planta

using System;

class MonitoreoIndustrial
{
    // 1. Variable global
    static double LimiteAlertaGlobal = 85.0;

    // 2. Función sin retorno
    static void MostrarEncabezado()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("    SISTEMA DE MONITOREO INDUSTRIAL     ");
        Console.WriteLine("========================================");
    }

    // 3. Función con retorno
    static bool ValidarTemperatura(double tempActual)
    {
        return tempActual > LimiteAlertaGlobal;
    }

    // 4. Función con paso por referencia
    static void CalibrarSensor(ref double temperatura, double ajuste)
    {
        temperatura += ajuste;
    }

    // 5. Ejecución principal
    static void Main()
    {
        MostrarEncabezado();

        Console.Write("Ingrese la temperatura del motor (°C): ");
        double lecturaSensor = double.Parse(Console.ReadLine());

        if (ValidarTemperatura(lecturaSensor))
            Console.WriteLine("¡PELIGRO! Temperatura excede el límite operativo.");
        else
            Console.WriteLine("Estado del motor: Operativo y estable.");

        // --- Modo Calibración ---
        Console.WriteLine("\n--- Modo Calibración ---");
        double ajusteTecnico = 2.5;

        CalibrarSensor(ref lecturaSensor, ajusteTecnico);

        Console.WriteLine($"Temperatura tras calibración de +{ajusteTecnico}°C: {lecturaSensor}°C");

        // --- Reto Modular: Procesamiento de múltiples lecturas ---
        Console.WriteLine("\n--- Procesamiento de múltiples lecturas ---");

        double[] loteLecturas = { 80.0, 82.5, -5.0, 90.0, 88.0 };
        double ajusteLote = 1.5;

        ProcesadorLecturas.ProcesarLecturas(loteLecturas, ajusteLote);
    }
}

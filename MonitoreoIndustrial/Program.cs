using System;

class MonitoreoIndustrial
{
    static double LimiteAlertaGlobal = 85.0;

    static void MostrarEncabezado()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("    SISTEMA DE MONITOREO INDUSTRIAL     ");
        Console.WriteLine("========================================");
    }

    static bool ValidarTemperatura(double tempActual)
    {
        return tempActual > LimiteAlertaGlobal;
    }

    static void Main()
    {
        MostrarEncabezado();

        Console.Write("Ingrese la temperatura del motor (°C): ");
        double lecturaSensor = double.Parse(Console.ReadLine());

        if (ValidarTemperatura(lecturaSensor))
            Console.WriteLine("¡PELIGRO! Temperatura excede el límite operativo.");
        else
            Console.WriteLine("Estado del motor: Operativo y estable.");
    }
}

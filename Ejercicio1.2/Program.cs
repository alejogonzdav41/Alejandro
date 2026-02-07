using System;

class Program
{
    static void Main()
    {

        // Ejemplos para demostrar el funcionamiento

        Console.WriteLine(SegundosAHora(45));
        Console.WriteLine(SegundosAHora(125));
        Console.WriteLine(SegundosAHora(3661));
    }

    static string SegundosAHora(int totalSegundos)
    {
        int horas = totalSegundos / 3600;
        int minutos = (totalSegundos % 3600) / 60;
        int segundos = totalSegundos % 60;

        return $"{horas:D2}:{minutos:D2}:{segundos:D2}";
    }
}

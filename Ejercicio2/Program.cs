using System;

class Program
{
    static void Main()
    {
        string numeroApostado = "0024";
        string numeroGanador = "1234";
        int apuesta = 1000;

        int premio = CalcularPremio(numeroApostado, numeroGanador, apuesta);

        Console.WriteLine("Premio obtenido: $" + premio);
    }

    static int CalcularPremio(string apostado, string ganador, int apuesta)
    {
        // 4 cifras en orden
        if (apostado == ganador)
            return apuesta * 4500;

        // 4 cifras en desorden
        if (MismosDigitos(apostado, ganador))
            return apuesta * 200;

        // Últimas 3 cifras en orden
        if (apostado.Substring(1, 3) == ganador.Substring(1, 3))
            return apuesta * 400;

        // Últimas 2 cifras en orden
        if (apostado.Substring(2, 2) == ganador.Substring(2, 2))
            return apuesta * 50;

        // Última cifra
        if (apostado[3] == ganador[3])
            return apuesta * 5;

        return 0;
    }

    static bool MismosDigitos(string a, string b)
    {
        char[] arrA = a.ToCharArray();
        char[] arrB = b.ToCharArray();

        Array.Sort(arrA);
        Array.Sort(arrB);

        return new string(arrA) == new string(arrB);
    }
}

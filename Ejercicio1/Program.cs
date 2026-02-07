using System;

// Primos en la serie de Fibonacci (primeros 5 números)

class Program
{
    static void Main()
    {
        FibonacciPrimos();
    }

    static void FibonacciPrimos()
    {
        int a = 0, b = 1;
        int contador = 0;

        while (contador < 5)
        {
            int fib = a;
            a = b;
            b = fib + b;

            if (EsPrimo(fib))
            {
                Console.WriteLine(fib);
                contador++;
            }
        }
    }

    static bool EsPrimo(int num)
    {
        if (num <= 1) return false;

        for (int i = 2; i <= Math.Sqrt(num); i++)
        {
            if (num % i == 0)
                return false;
        }

        return true;
    }
}
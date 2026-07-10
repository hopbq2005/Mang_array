using System;

class Program
{
    static void Main(string[] args)
    {
        int[] primeNumbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
       
        foreach (var num in primeNumbers)
        {
            Console.Write(num + " ");
        }
        
        Console.WriteLine();
    }
}
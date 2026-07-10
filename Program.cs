using System;

using System;

class Program
{
    static void Main(string[] args)
    {
        int[] primeNumbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
       
        // SỬA Ở ĐÂY: Thêm dấu ngoặc kép cho các phần tử chuỗi
        var array = new string[] { "1", "3", "e", "y", "a" };

        foreach (var ar in array)
        {
            Console.Write(ar + " ");
        }

        foreach (var num in primeNumbers)
        {
            Console.Write(num + " ");
        }
        
        Console.WriteLine();
    }
}
using System;
class Sum
{
    public static void Main(string[] args)
    {
        int a, b,sum;
        float avg;
        Console.WriteLine("Enter first number:");
        a = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter second number:");
        b = Convert.ToInt32(Console.ReadLine());
        sum = a + b;
        avg = sum / 2;
        Console.WriteLine("Sum is:" + sum);
        Console.WriteLine("Average is:" + avg);
        Console.ReadKey();
      

    }
}
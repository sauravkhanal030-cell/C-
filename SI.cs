using System;

class SI
{
    public static void Main(string[] args)
    {
        int p;
        decimal si,t,r;
        Console.WriteLine("Enter principal:");
        p = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter time:");
        t = Convert.ToDecimal(Console.ReadLine());
        Console.WriteLine("Enter rate:");
        r = Convert.ToDecimal(Console.ReadLine());
        si =(p * t * r) / 100;
        Console.WriteLine("Simple Interest is:" + si);

    }
}

using System;
class Array1{
    public static void Main(string[] args)
    {
        int[] arr=new int[10];
        Console.WriteLine("Enter the numbers:");
        for(int i=0;i<arr.Length;i++)
        {
            arr[i]=Convert.ToInt32(Console.ReadLine());

        }
        Console.WriteLine("Numbers are:");
        for(int i=0;i<arr.Length;i++)
        {
            Console.Write(arr[i]+ ",");

        }
    }
}
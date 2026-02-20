using System;
class Array_desc{
    public static void Main(string[] args)
    {
        int temp;
        int[] arr=new int[10];
        Console.WriteLine("Enter 10 numbers:");
        for(int i=0;i<arr.Length;i++){
            Console.WriteLine("Enter number {0}:",i+1);
            arr[i]=Convert.ToInt32(Console.ReadLine());

        }
        for(int i=0;i<arr.Length;i++)
        {
            for(int j=i+1;j<arr.Length;j++)
            {
                if(arr[j]>arr[i])
                {
                    temp=arr[j];
                    arr[j]=arr[i];
                    arr[i]=temp;
                }
            }
        }
        for(int i=0;i<arr.Length;i++)
        {
            Console.Write(arr[i]+",");
        }

    }
}
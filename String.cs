﻿﻿using System;
class String_1{
    public static void Main(string[] args)
    {
        string s="Hello";
        string s2="Nepal";
        Console.WriteLine("Concatenation"+string.Concat(s," " ,s2));
        Console.WriteLine("Length of string:"+s.Length);
        Console.WriteLine("Remove:"+s2.Remove(2,3));
        string s3="  hello Nepal";
        Console.WriteLine("Trim:"+s3.Trim());
        Console.WriteLine("GetTYpe:"+s3.GetType());
        Console.WriteLine("Clone:"+s.Clone());
        Console.WriteLine("Upper:"+s3.ToUpper());
        Console.WriteLine("Lower:"+s3.ToLower());
        Console.WriteLine("Replace:"+s2.Replace("Nepal","World"));
        Console.WriteLine("Insert:"+s.Insert(5,"World"));
        Console.WriteLine("Substring:"+s.Substring(1));
        Console.WriteLine("Copy:"+string.Copy(s2));
        Console.WriteLine("Compare:"+string.Compare(s,s2));
        Console.WriteLine("Index:"+s3.IndexOf("p"));
        string s4="Nepal";
        Console.WriteLine("Equals:"+s2.Equals(s4));
        string s5="pa";
        Console.WriteLine("Contains:"+s4.Contains(s5));



        
    }
}
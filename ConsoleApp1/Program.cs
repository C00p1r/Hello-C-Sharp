using System;
using System.CodeDom.Compiler;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.Write("input a number: ");
            
            int num = int.Parse(Console.ReadLine());
            Console.WriteLine("you input: " + Convert.ToString(num));
            //string[] names = new string[10];
            //for (int i = 0; i < names.Length; i++)
            //{
            //    Console.Write("enter some name: ");
            //    string str = Console.ReadLine();
            //    if (str.Replace(" ", "").Length > 0)
            //    {
            //        names[i] = str;
            //        Console.WriteLine($"we get {names[i]}");
            //    }
            //} 
           
        }
    }
    internal class Debug<T>
    {
        public static void Log(T it) // 將 private 改為 public 以修正 CS0122
        {
            Console.WriteLine(it);
        }

    }
    internal class A
    {
        static A()
        { Console.WriteLine("A inited"); }
    }
}

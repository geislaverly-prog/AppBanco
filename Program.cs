using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("qual é seu nome?");
            string? nome = Console.ReadLine();
            Console.WriteLine($"Olá, {nome} seja bem vindo(a)!,ta?");
            Console.ReadLine();
        }
    }
}
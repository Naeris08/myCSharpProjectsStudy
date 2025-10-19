// See https://aka.ms/new-console-template for more information
using System;
using System.Xml.Serialization;

namespace PrimeiroProjeto
{
    class Program
    {
        static void Main(string[] args)
        {
            int idade = 32;
            double saldo = 10.35784;
            string name = "Carlos";

            Console.WriteLine("{0} tem {1} anos e tem saldo igual a {2:F2} reais", name, idade, saldo);

            Console.WriteLine($"{name} tem {idade} anos e um saldo igual a R${saldo:F2}");
        }
    }
}
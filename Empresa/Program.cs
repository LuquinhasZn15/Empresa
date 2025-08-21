using System;
using Empresa;

class Program
{
    static void Main()
    {
        Vendedores vendedores = new Vendedores();
        vendedores.Nome = "João Silva"; // Atribuindo o nome do vendedor

        Gerente gerente = new Gerente();
        gerente.Nome = "Maria Oliveira"; // Atribuindo o nome do gerente

        Console.WriteLine($"Vendedor: {vendedores.Nome}, Comissão: {vendedores.comissao()}");
        Console.WriteLine($"Gerente: {gerente.Nome}, Comissão: {gerente.comissao()}");




    }
}

    

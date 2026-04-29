using System;
using System.Collections.Generic;

namespace BikeShareSP
{
    class Program
    {
        // Estrutura de dados simples para simular o banco de dados (UC1)
        static List<string> bicicletas = new List<string> { "Caloi City - ID 001", "Monark Urban - ID 002" };

        static void Main(string[] args)
        {
            Console.WriteLine("=== BikeShare SP - Sistema de Gestão (Versão Alpha) ===");

            bool emExecucao = true;
            while (emExecucao)
            {
                Console.WriteLine("\nSelecione uma opção:");
                Console.WriteLine("1 - Listar Bicicletas Disponíveis [REQ-01]");
                Console.WriteLine("2 - Cadastrar Nova Bicicleta [REQ-02]");
                Console.WriteLine("3 - Realizar Aluguel [REQ-03]");
                Console.WriteLine("0 - Sair");
                Console.Write("Opção: ");

                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        ListarBikes(); // Implementado (UC1)
                        break;
                    case "2":
                        // TODO: Implementar Cadastro conforme [REQ-02] da UC4
                        Console.WriteLine("Funcionalidade em desenvolvimento...");
                        break;
                    case "3":
                        Console.WriteLine("---Realizar Aluguel---");
                        Console.Write("Digite o nome da bicicleta: ");
                        //Ler o que foi digitado e salvar na variavel
                        string bikeBusca = Console.ReadLine();
                        //Criar a variavel para controla se a bike foi encontrada
                        //Começar como "false" (não encontrada) até provar o contrario
                        bool encontrada = false;
                        //Percorre a lista da bicicleta até o final (Count)
                        for (int i = 0; i < bicicletas.Count; i++)
                        {
                            //Compara o nome de cada bike da lista com a do usuario
                            if (bicicletas[i] == bikeBusca)
                            {
                                bicicletas.RemoveAt(i);
                                Console.WriteLine("\nBicicleta alugada com sucesso!");
                                encontrada = true;
                                break;
                            }
                        }

                        if (!encontrada)
                        {
                            Console.WriteLine("Erro: bicicleta não encontrada!");
                        }
                        break;

                    case "0":
                        emExecucao = false;
                        break;
                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }
        }

        static void ListarBikes()
        {
            Console.WriteLine("\n--- Bicicletas no Sistema ---");
            foreach (var bike in bicicletas)
            {
                Console.WriteLine($"- {bike}");
            }
        }
    }
}
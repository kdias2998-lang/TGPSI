using System;
using System.Collections.Generic;

namespace ProjetoTGPSI
{
    class Program
    {
        static List<string> alunos = new List<string>();

        static void Main(string[] args)
        {
            int opcao = 0;

            while (opcao != 4)
            {
                Console.Clear();

                Console.WriteLine("=== SISTEMA TGPSI ===");
                Console.WriteLine("1 - Adicionar aluno");
                Console.WriteLine("2 - Listar alunos");
                Console.WriteLine("3 - Remover aluno");
                Console.WriteLine("4 - Sair");
                Console.Write("Escolha uma opção: ");

                opcao = Convert.ToInt32(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        AdicionarAluno();
                        break;

                    case 2:
                        ListarAlunos();
                        break;

                    case 3:
                        RemoverAluno();
                        break;

                    case 4:
                        Console.WriteLine("Programa encerrado.");
                        break;

                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }

                Console.WriteLine("\nPressione ENTER para continuar...");
                Console.ReadLine();
            }
        }

        static void AdicionarAluno()
        {
            Console.Write("Nome do aluno: ");
            string nome = Console.ReadLine();

            alunos.Add(nome);

            Console.WriteLine("Aluno adicionado com sucesso!");
        }

        static void ListarAlunos()
        {
            Console.WriteLine("\n=== LISTA DE ALUNOS ===");

            if (alunos.Count == 0)
            {
                Console.WriteLine("Nenhum aluno registado.");
            }
            else
            {
                for (int i = 0; i < alunos.Count; i++)
                {
                    Console.WriteLine($"{i + 1} - {alunos[i]}");
                }
            }
        }

        static void RemoverAluno()
        {
            ListarAlunos();

            if (alunos.Count > 0)
            {
                Console.Write("\nNúmero do aluno a remover: ");
                int numero = Convert.ToInt32(Console.ReadLine());

                if (numero > 0 && numero <= alunos.Count)
                {
                    alunos.RemoveAt(numero - 1);
                    Console.WriteLine("Aluno removido!");
                }
                else
                {
                    Console.WriteLine("Número inválido.");
                }
            }
        }
    }
}
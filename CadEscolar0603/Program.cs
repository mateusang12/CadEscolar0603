using System;
using System.Collections.Generic;
using System.Text;

namespace CadEscolar0603
{
    class Program
    {
        static List<Pessoa> cadastro = new List<Pessoa>();

        static void Main()
        {
            string opcao = "";
            while (opcao != "-1")
            {
                
                Console.WriteLine("\n===== GESTÃO ACADÊMICA =====");
                Console.WriteLine("\n1 -> Cadastrar ALuno| 2 -> Cadastrar Professor| 3 -> Mostrar Lista| -1 -> Sair");
                Console.WriteLine("Escolha:");
                opcao = Console.ReadLine();
                Console.Clear();

                try
                {
                    if (opcao == "1") CadastrarAluno();
                    else if (opcao == "2") CadastrarProfessor();
                    else if (opcao == "3") ListarPessoas();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Escolha uma opção válida");
                    Console.Clear();
                     
                }
            }
        }
        static string LerNome()
        {
            while (true)
            {
                Console.WriteLine("=== CADASTRO ===");
                Console.WriteLine("Nome:");
                string n = Console.ReadLine();
                if (!string.IsNullOrEmpty(n) && !n.Any(char.IsDigit))
                    return n;
                Console.WriteLine("Nome não pode conter números.");
            }
        }

        static string LerCPF()
        {
            while (true)
            {
                Console.WriteLine("CPF (11 dígitos):");
                string cpf = Console.ReadLine();
                if (cpf.Length == 11 && cpf.All(char.IsDigit))
                    return cpf;
                Console.WriteLine("CPF inválido");
                
            }
        }

        static void CadastrarAluno()
        {
            try
            {
                Aluno a = new Aluno();
                a.Nome = LerNome();
                a.CPF = LerCPF();
                Console.WriteLine("Data Nascimento (dd/mm/aaaa):");
                a.DataNascimento = DateTime.Parse(Console.ReadLine());
                Console.Clear();

                Console.WriteLine("Quantas notas?");
                int qtd = int.Parse(Console.ReadLine());
                for (int i = 0; i < qtd; i++)
                {
                    Console.WriteLine($"Nota {i + 1}");
                    a.Notas.Add(double.Parse(Console.ReadLine()));
                }
                cadastro.Add(a);
                Console.WriteLine($"Aluno {a.Matricula} cadastrado");
                 
            }
            catch (FormatException)
            {
                Console.WriteLine("Formato de data inválido.");
                Console.Clear();
            }
             
        }

        static void CadastrarProfessor()
        {
            try
            {
                Console.Clear();
                Professor p = new Professor();
                p.Nome = LerNome();
                p.CPF = LerCPF();
                Console.WriteLine("Data Nascimento(dd/mm/aaaa):");
                p.DataNascimento = DateTime.Parse(Console.ReadLine());
                Console.Clear();
                Console.WriteLine("Salário:");
                p.Salario = decimal.Parse(Console.ReadLine());
                Console.WriteLine("Disciplina:");
                p.Disciplina = Console.ReadLine();

                Console.WriteLine("Quantas turmas?");
                int qtd = int.Parse(Console.ReadLine());
                for (int i = 0; i < qtd; i++)
                {
                    char letraTurma = (char)('A' + i);
                    p.Turmas.Add(letraTurma.ToString());
                }
                cadastro.Add(p);
                Console.WriteLine("Professor cadastrado");
            }
            catch (FormatException)
            {
                Console.WriteLine("Entrada inválida");
                Console.Clear();
            }
        }

        static void ListarPessoas()
        {
            Console.Clear();
            Console.WriteLine("\n=== LISTA DE REGISTROS ===");
           
            if (cadastro.Count == 0)
            {
                Console.WriteLine("Nenhum registro encontrado");
            }
            else
            {
                foreach(var p in cadastro)
                {
                    p.ExibirDados();
                }
            }

            string teclaVoltar = "";
            while (teclaVoltar != "4")
            {
                Console.WriteLine("\nTecle 4 para voltar ao Menu.");
                teclaVoltar = Console.ReadLine();
                Console.Clear();
            }
             

        }
        
    }

    
}
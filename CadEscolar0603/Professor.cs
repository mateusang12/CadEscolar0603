using System;
using System.Collections.Generic;
using System.Text;

namespace CadEscolar0603
{
    class Professor : Pessoa
    {
        public decimal Salario {  get; set; }

        public string Disciplina { get; set; }
        public List<string> Turmas { get; set; } = new List<string>();

        public override void ExibirDados()
        {
            base.ExibirDados();
            Console.WriteLine($"Salário: R${Salario:F2}");
            Console.WriteLine($"Disciplina: {Disciplina}");
            Console.WriteLine($"Turmas:{string.Join(", ", Turmas)}");
            Console.WriteLine();
        }
    }
}

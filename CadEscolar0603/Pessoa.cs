using System;
using System.Collections.Generic;
using System.Text;

namespace CadEscolar0603
{
    abstract class Pessoa
    {
        public string Nome { get; set; }
        public string CPF { get; set; }
        public DateTime DataNascimento { get; set; }

        public virtual void ExibirDados()
        {
            Console.WriteLine($"Nome: {Nome} | CPF: {CPF} | Nascimento: {DataNascimento:dd/MM/yyyy}");
        }
    }
}

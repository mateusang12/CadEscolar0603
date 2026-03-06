using System;
using System.Collections.Generic;
using System.Text;

namespace CadEscolar0603
{
    class Aluno : Pessoa
    {
        private static int contadorSequencia = 1;
        public string Matricula {  get; private set; }
        public List<double> Notas { get; set; } = new List<double>();
        public double Media => Notas.Count > 0 ? Notas.Average() : 0;

        public Aluno()
        {
            int anoAtual = DateTime.Now.Year;
            this.Matricula = $"{anoAtual}{contadorSequencia:D2}";
            contadorSequencia++;
        }

        public override void ExibirDados()
        {
            base.ExibirDados();
            Console.WriteLine($"Matricula: {Matricula} | Média: {Media:F2}");
            Console.WriteLine();
        }
    }
}

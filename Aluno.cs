using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProvaApp
{
    public enum StatusAluno { REPROVADO, APROVADO };

    public class Aluno
    {
		private String nome;
        private int nota;
		private StatusAluno status;

		public StatusAluno pStatus
		{
			get { return status; }
			set { status = value; }
		}

		public String pNome
        {
			get { return nome; }
			set { nome = value; }
		}

		public int pNota
        {
			get { return nota; }
			set { nota = value; }
		}

		public Aluno(string nomeAluno, int notaAluno)
		{
			this.nome = nomeAluno;
			this.nota = notaAluno;
		}

		public void ExibirSituacao(int maxQuest, int media)
		{
			if (this.pStatus == StatusAluno.REPROVADO)
				Console.WriteLine("\n Infelizmente você foi reprovado, tente novamente!");

            if (this.pStatus == StatusAluno.APROVADO)
                Console.WriteLine("\n PARABÉNS, VOCÊ FOI APROVADO!!!");

            Console.WriteLine(" Nota final: " + this.pNota + "/" + maxQuest);
            Console.WriteLine(" Média: " + media);
        }
	}
}

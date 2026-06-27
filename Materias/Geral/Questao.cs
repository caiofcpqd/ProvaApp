using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProvaApp.Materias.Geral
{
    public class Questao : DicaPlus
    {
        private string pergunta;
        private string palavra_chave;

        public string pPergunta
        {
            get { return pergunta; }
            set { pergunta = value; }
        }

        public string pPalavraChave
        {
            get { return palavra_chave; }
            set { palavra_chave = value; }
        }

        public Questao(string perg, string chave, string dica=null)
        {
            pPergunta = perg;
            pPalavraChave = chave;

            this.pDica = dica;

            if (dica != null)
                this.pOnDica = true;
        }

        public void ExibirQuestao(int ID)
        {
            Console.WriteLine("\n " + ID + "° Questão: " + pPergunta);

            if (this.pOnDica)
                Console.WriteLine(" Dica: " + this.pDica);
        }

        public int RandQuestao(int max)
        {
            var rand = new Random();
            int[] quest = new int[max];

            return rand.Next(quest.Length);
        }

        public bool ObterResultado(int indexQuest, int questao, Questao[] questoes)
        {
            questoes[indexQuest].ExibirQuestao(questao);

            string respos = Console.ReadLine();
            string result = questoes[indexQuest].pPalavraChave;

            return respos.Contains(result, StringComparison.OrdinalIgnoreCase);
        }
    }
}

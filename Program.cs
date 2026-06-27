using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using ProvaApp.Materias.Geral;

namespace ProvaApp
{
    public class Program
    {
        static void Main()
        {
            Questao[] questoes = new Questao[10];

            questoes[0] = new Questao("Quem é o maior artilheiro da seleção brasileira? R: ", "neymar");
            questoes[1] = new Questao("Qual é a capital do Brasil? R: ", "brasilia");
            questoes[2] = new Questao("Quem pintou a Mona Lisa? R: ", "leonardo");
            questoes[3] = new Questao("Qual o maior planeta do Sistema Solar? R: ", "jupiter");
            questoes[4] = new Questao("Em que linguagem o .NET foi originalmente desenvolvido pela Microsoft? R: ", "c#");
            questoes[5] = new Questao("Qual é o oceano que banha a costa leste do Brasil? R: ", "atlantico");
            questoes[6] = new Questao("Quem descobriu o Brasil segundo a história tradicional? R: ", "cabral");
            questoes[7] = new Questao("Qual é a montanha mais alta do mundo? R: ", "everest", "eve....");
            questoes[8] = new Questao("Quem escreveu Dom Casmurro? R: ", "machado");
            questoes[9] = new Questao("Qual é o símbolo químico da água? R: ", "h2o", "h.o");

            int pontos = 0;
            int status = 0;
            int maxQuest = 10;
            int media = (maxQuest) / 2;

            List<int> questsAplicadas = new List<int>();

            for (int questao = 0; questao < maxQuest; questao++)
            {
                int indexQuest = questoes[questao].RandQuestao(10);

                while (true)
                {
                    bool isInList = questsAplicadas.IndexOf(indexQuest) != -1;

                    if (isInList)
                        indexQuest = questoes[questao].RandQuestao(10);
                    else
                        break;
                }

                questsAplicadas.Add(indexQuest);

                bool result = questoes[indexQuest].ObterResultado(indexQuest, questao + 1, questoes);

                if (result)
                    pontos++;
            }

            Aluno aluno = new Aluno("Caio Fonseca Caxias", pontos);

            if (aluno.pNota >= media)
                status = 1;

            aluno.pStatus = (StatusAluno)status;
            aluno.ExibirSituacao(maxQuest, media);

            Console.ReadKey();
        }
    }
}

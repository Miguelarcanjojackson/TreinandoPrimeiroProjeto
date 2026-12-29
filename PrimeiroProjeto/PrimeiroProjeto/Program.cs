
using System;
using System.Globalization;


namespace Caixa_Classes {

    internal class Program { // isso aqui serve para deixar algo mais privado para coisas de fora externa nao tenha acesso so os de dentros como classes auxiliares 


        static void Main(string[] args) { // ponto de entrada

            int pontuacao_jogador_1 = 0;
            int pontuacao_jogador_2 = 0;


            for (int i = 1; i <= 10; i++) {

                Console.Write($"Jogador 1 Digite numero {i} = ");
                int resposta_jogador_1 = int.Parse( Console.ReadLine() );
                Console.WriteLine("");


                Console.Write($"Jogador 2 Digite numero {i} = ");
                int respostas_jogador_2 = int.Parse( Console.ReadLine() );
                Console.WriteLine("");


                if(resposta_jogador_1 > respostas_jogador_2) {

                    pontuacao_jogador_1++;

                    Console.WriteLine("Jogador 1 venceu essa rodada!");
                    Console.WriteLine("");

                }else if (respostas_jogador_2 > resposta_jogador_1) {

                    pontuacao_jogador_2++;

                    Console.WriteLine("Jogador 2 venceu essa rodada!!");
                    Console.WriteLine("");

                }
                else {

                    Console.WriteLine("Rodada deu Empate");
                    Console.WriteLine("");
                }
                            
            }

            Console.WriteLine("Jogo encerrado!!!");

            if (pontuacao_jogador_1 > pontuacao_jogador_2) {

                Console.WriteLine("Jogador 1 venceu o jogo!!!");

            }else if (pontuacao_jogador_2 > pontuacao_jogador_1) {

                Console.WriteLine("Jogador 2  venceu o jogo!!!");

            }
            else {
                Console.WriteLine("O jogo deu empate!!!");
            }
            
            









        }









    }





    

}

// usain.System usain system.Globalization namespace caixa de  classes internal class progran static void main (string[] args)
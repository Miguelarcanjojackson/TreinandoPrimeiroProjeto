
using System;
using System.Globalization;


namespace Caixa_Classes {

    internal class Program { // isso aqui serve para deixar algo mais privado para coisas de fora externa nao tenha acesso so os de dentros como classes auxiliares 


        static void Main(string[] args) { // ponto de entrada

            int quantidade_aprovados = 0;
            int quantidade_reprovados = 0;
            int quantidade_estudantes_exame = 0;


            for (int i = 1; i <=5; i++) {

                Console.WriteLine("Digite a nota 1 = ");
                double nota_1 = double.Parse(Console.ReadLine());
                Console.WriteLine("");

                Console.WriteLine("Digite a nota 2 = ");
                double nota_2 = double.Parse(Console.ReadLine());
                Console.WriteLine("");

                Console.WriteLine("Digite a nota 3 = ");
                double nota_3 = double.Parse(Console.ReadLine());
                Console.WriteLine("");


                double media = (nota_1 + nota_2 + nota_3) / 3;


                if (media >= 7.0) {

                    Console.WriteLine("Aprovado!!");
                    quantidade_aprovados++;
                    Console.WriteLine("");

                }else if (media >= 5 && media <= 6.9) {

                    Console.WriteLine("Recuperação!!!");
                    quantidade_estudantes_exame++;
                    Console.WriteLine("");


                }
                else {
                    Console.WriteLine("Reprovado!!");
                    quantidade_reprovados++;
                    Console.WriteLine("");
                }

                
                            
            }

            Console.WriteLine($"A quantidade de alunos que passaram foi de {quantidade_aprovados}");
            Console.WriteLine($"A quantidade de alunos que foi para recuperação foi de {quantidade_estudantes_exame}");
            Console.WriteLine($"A quantidade de alunos que foi para reprovação foi de {quantidade_reprovados}");









        }









    }





    

}

// usain.System usain system.Globalization namespace caixa de  classes internal class progran static void main (string[] args)
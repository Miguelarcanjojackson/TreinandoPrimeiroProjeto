using System;
using System.Globalization;


namespace Caixa_Classes {

    internal class Program { // isso aqui serve para deixar algo mais privado para coisas de fora externa nao tenha acesso so os de dentros como classes auxiliares 


        static void Main(string[] args) {

            int total_Lula = 0;
            int total_Bolsonaro = 0;
            int total_nulos = 0;
            int total_brancos = 0;
            int total_invalidos = 0;

            String vencendor = "LuLa";
            String vencendor_2 = "Bolsonaro";

            for (int i = 1; i <= 10; i++) {

                Console.Write("Digite 0 para nulo | Digite 9 para branco | Digite 1 Bolsonaro | Digite 2 Lula | Qualquer outro invalido !!! = ");
                int reposta_do_usuario = int.Parse(Console.ReadLine());
                Console.WriteLine("");

                if (reposta_do_usuario == 1) {

                    total_Bolsonaro++;

                }else if (reposta_do_usuario == 2) {

                    total_Lula++;

                }else if (reposta_do_usuario == 9) {

                    total_brancos++;

                }else if (reposta_do_usuario == 0) {

                   total_nulos++;

                }
                else {

                    total_invalidos++;
                }
                            
            }

            Console.WriteLine($"total de voto Bolsonaro = {total_Bolsonaro}");
            Console.WriteLine($"Total de voto Lula = {total_Lula}");
            Console.WriteLine($"Total de voto branco = {total_brancos}");
            Console.WriteLine($"Total de voto nulos = {total_nulos}");
            Console.WriteLine($"Total de voto invalidos = {total_invalidos}");
            Console.WriteLine("");

            if (total_Bolsonaro > total_Lula) {

                Console.WriteLine("Bolsonaro vencendor");

            }else if (total_Lula > total_Bolsonaro) {

                Console.WriteLine("Lula vencendor");

            }
            else {

                Console.WriteLine("Empate Segundo turno!!!");
            }







        }









    }





    

}

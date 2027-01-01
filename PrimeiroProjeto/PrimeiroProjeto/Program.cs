
using System;
using System.Globalization;


namespace Caixa_Classes {

    internal class Program { // isso aqui serve para deixar algo mais privado para coisas de fora externa nao tenha acesso so os de dentros como classes auxiliares 


        static void Main(string[] args) { // ponto de entrada



            while (true) {

                Console.Write("Crie seu login = ");
                string login_do_usuario = Console.ReadLine();
                Console.WriteLine("Login criado com sucesso !!!");
                Console.WriteLine("");

                Console.Write("Crie sua senha = ");
                int senha_do_usuario = int.Parse(Console.ReadLine());
                Console.WriteLine("Senha criada com sucesso !!!");

                Console.WriteLine("");

                Console.WriteLine("========= APLICATIVO =========");
                Console.WriteLine("");

                Console.Write("Digite seu login Cadastrado = ");
                string login_cadastrado_usuario = Console.ReadLine();
                Console.WriteLine("");

                Console.Write("Digite sua senha cadastrada = ");
                int senha_cadastrada_usuario = int.Parse(Console.ReadLine());
                Console.WriteLine("");


                if(login_cadastrado_usuario == login_do_usuario && senha_do_usuario == senha_cadastrada_usuario) {

                    Console.WriteLine("");
                    Console.WriteLine("Login feito !!!");
                    Console.WriteLine("Acesso permitido");
                    Console.WriteLine("");
                    break;

                }
                else {

                    Console.WriteLine("Acesso negado login incorreto tente novamente!!!");
                    continue;
                }

             

              



                         
            }








        }









    }





    

}

// usain.System usain system.Globalization namespace caixa de  classes internal class progran static void main (string[] args)
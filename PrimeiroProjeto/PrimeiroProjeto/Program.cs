
using System;
using System.Globalization;


namespace Caixa_Classes {

    internal class Program { // isso aqui serve para deixar algo mais privado para coisas de fora externa nao tenha acesso so os de dentros como classes auxiliares 


        static void Main(string[] args) { // ponto de entrada

            int solicitacao_aprovada = 0;
            int solicitacao_recusada = 0;

            for (int i = 1; i <=20; i++) {

                Console.Write("Digite sua idade = ");
                int idade = int.Parse(Console.ReadLine());
                Console.WriteLine("");

                Console.Write("Digite o Salario Mensal = ");
                double salario_mensal = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                Console.WriteLine("");

                Console.Write("Digite o valor Solicitado emprestimo = ");
                double valor_solicitado = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                Console.WriteLine("");

                Console.Write("Possui dividas? = ");
                String dividas = Console.ReadLine();
                Console.WriteLine("");

                if (idade >=18) {

                    if (salario_mensal >= 2000.0) {

                        if (valor_solicitado > salario_mensal * 10) {

                            Console.WriteLine("Valor solicitado não pode ultrapassar 10 vezes o salario !!");
                            solicitacao_recusada++;

                        }
                        else {

                            if (dividas.Equals("s")) {

                                Console.WriteLine("Clientes com dividas não pode receber aprovação");
                                solicitacao_recusada++;
                            }
                            else {

                                solicitacao_aprovada++;
                            }
                        }

                    }
                    else {

                        Console.WriteLine("Salario abaixo do esperado 2000R$");
                        solicitacao_recusada++;
                    }

                }
                else {

                    Console.WriteLine("Menor de idade não pode solicitar emprestimo!!!");
                    solicitacao_recusada++;

                }
                

                          
            }


            Console.WriteLine($"A quantidade de solicitações aprovadas foi {solicitacao_aprovada} aprovadas ");
            Console.WriteLine($"A quantidade de solicitações recusadas foi {solicitacao_recusada} recusadas ");









        }









    }





    

}

// usain.System usain system.Globalization namespace caixa de  classes internal class progran static void main (string[] args)
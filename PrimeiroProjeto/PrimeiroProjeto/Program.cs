using System;
using System.Globalization;


namespace Caixa_Classes {

    internal class Program { // isso aqui serve para deixar algo mais privado para coisas de fora externa nao tenha acesso so os de dentros como classes auxiliares 


        static void Main(string[] args) { // ponto de entrada


            for (int i = 1; i <= 10; i++) {

                Console.Write("Digite o tipo do veiculo = ");
                String tipo_do_veiculo = Console.ReadLine().ToLower(); // vai pegar e transformar em menor
                Console.WriteLine("");

                Console.Write("Digite a quantidade de horas estacionadas = ");
                int horas_estacionadas = int.Parse(Console.ReadLine());
                Console.WriteLine("");

                Console.Write("Voçe é mensalista  S ou N ? = ");
                String r_do_usuario = Console.ReadLine().ToLower(); // vai pegar e transformar em menor
                Console.WriteLine("");


                if(tipo_do_veiculo.Equals("moto")) {

                    if (r_do_usuario.Equals("s")) {

                        if (horas_estacionadas >= 8) {


                            double valor_total = 3 * horas_estacionadas;
                            double valor_final = valor_total - (valor_total * 0.3);

                            Console.WriteLine($"Valor total a pagar moto com 30 % de desconto é = {valor_final.ToString("F2")}");
                            Console.WriteLine("");







                        }
                        else {

                            double valor_total = 3 * horas_estacionadas;
                            double valor_final = valor_total - (valor_total * 0.2);

                            Console.WriteLine($"Valor total a pagar moto com 20 % de desconto é = {valor_final.ToString("F2")}");
                            Console.WriteLine("");



                        }


                    }
                    else {

                        if(horas_estacionadas >= 8) {

                            double valor_total = 3 * horas_estacionadas;
                            double valor_final = valor_total - (valor_total * 0.1);


                            Console.WriteLine($"Valor total a pagar moto com 10 % de desconto é = {valor_final.ToString("F2")}");
                            Console.WriteLine("");



                        }
                        else {

                            double valor_total = 3 * horas_estacionadas;
                            Console.WriteLine($"Valor total a pagar moto com 0 % de desconto é = {valor_total.ToString("F2")}");
                            Console.WriteLine("");


                        }
                    }

                }

                if (tipo_do_veiculo.Equals("carro")) {

                    if (r_do_usuario.Equals("s")) {

                        if (horas_estacionadas >= 8) {


                            double valor_total = 5 * horas_estacionadas;
                            double valor_final = valor_total - (valor_total * 0.3);

                            Console.WriteLine($"Valor total a pagar carro com 30 % de desconto é = {valor_final.ToString("F2")}");
                            Console.WriteLine("");







                        }
                        else {

                            double valor_total = 5 * horas_estacionadas;
                            double valor_final = valor_total - (valor_total * 0.2);

                            Console.WriteLine($"Valor total a pagar carro é  com 20 % de desconto é = {valor_final.ToString("F2")}");
                            Console.WriteLine("");



                        }


                    }
                    else {

                        if (horas_estacionadas >= 8) {

                            double valor_total = 5 * horas_estacionadas;
                            double valor_final = valor_total - (valor_total * 0.1);


                            Console.WriteLine($"Valor total a pagar  carro com 10 % de desconto é = {valor_final.ToString("F2")}");
                            Console.WriteLine("");



                        }
                        else {

                            double valor_total = 5 * horas_estacionadas;
                            Console.WriteLine($"Valor total a pagar com 0 % de desconto é = {valor_total.ToString("F2")}");
                            Console.WriteLine("");


                        }
                    }

                }

                if (tipo_do_veiculo.Equals("caminhao")) {

                    if (r_do_usuario.Equals("s")) {

                        if (horas_estacionadas >= 8) {


                            double valor_total = 10 * horas_estacionadas;
                            double valor_final = valor_total - (valor_total * 0.3);

                            Console.WriteLine($"Valor total a pagar caminhao com 30 % de desconto é = {valor_final.ToString("F2")}");
                            Console.WriteLine("");







                        }
                        else {

                            double valor_total = 10 * horas_estacionadas;
                            double valor_final = valor_total - (valor_total * 0.2);

                            Console.WriteLine($"Valor total a pagar caminhao é  com 20 % de desconto é = {valor_final.ToString("F2")}");
                            Console.WriteLine("");



                        }


                    }
                    else {

                        if (horas_estacionadas >= 8) {

                            double valor_total = 10 * horas_estacionadas;
                            double valor_final = valor_total - (valor_total * 0.1);


                            Console.WriteLine($"Valor total a pagar  caminhao com 10 % de desconto é = {valor_final.ToString("F2")}");
                            Console.WriteLine("");



                        }
                        else {

                            double valor_total = 10 * horas_estacionadas;
                            Console.WriteLine($"Valor total a pagar com 0 % de desconto é = {valor_total.ToString("F2")}");
                            Console.WriteLine("");


                        }
                    }

                }



            }
            
            






        }









    }





    

}

// usain.System usain system.Globalization namespace caixa de  classes internal class progran static void main (string[] args)
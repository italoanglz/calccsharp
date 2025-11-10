using System;

class Program
{
    static void Main()
    {
        int opcao;
        double num1, num2, resultado = 0;

        // Mostra as opções 

        do
        {
            Console.Clear();
            Console.WriteLine("Opções de calculo");
            Console.WriteLine("1 - Soma");
            Console.WriteLine("2 - Subtração");
            Console.WriteLine("3 - Multiplicação");
            Console.WriteLine("4 - Divisão");
            Console.WriteLine("5 - Módulo (resto)");
            Console.WriteLine("6 - Raiz quadrada");
            Console.WriteLine("7 - Sair");
            Console.Write("\nEscolha uma opção: ");
            opcao = int.Parse(Console.ReadLine());

            Console.Clear();

            // Executa a operação escolhida

            switch (opcao)
            {
                case 1:
                    Console.Write("Digite o primeiro número: ");
                    num1 = double.Parse(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    num2 = double.Parse(Console.ReadLine());
                    resultado = num1 + num2;
                    Console.WriteLine($"\nSoma: {resultado}");
                    break;

                case 2:
                    Console.Write("Digite o primeiro número: ");
                    num1 = double.Parse(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    num2 = double.Parse(Console.ReadLine());
                    resultado = num1 - num2;
                    Console.WriteLine($"\nSubtração: {resultado}");
                    break;

                case 3:
                    Console.Write("Digite o primeiro número: ");
                    num1 = double.Parse(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    num2 = double.Parse(Console.ReadLine());
                    resultado = num1 * num2;
                    Console.WriteLine($"\nMultiplicação: {resultado}");
                    break;

                case 4:
                    Console.Write("Digite o primeiro número: ");
                    num1 = double.Parse(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    num2 = double.Parse(Console.ReadLine());
                    if (num2 == 0)
                        Console.WriteLine("\nErro! Não dá pra dividir por zero.");
                    else
                    {
                        resultado = num1 / num2;
                        Console.WriteLine($"\nDivisão: {resultado}");
                    }
                    break;

                case 5:
                    Console.Write("Digite o primeiro número: ");
                    num1 = double.Parse(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    num2 = double.Parse(Console.ReadLine());
                    if (num2 == 0)
                        Console.WriteLine("\nErro! Não dá pra fazer módulo com zero.");
                    else
                    {
                        resultado = num1 % num2;
                        Console.WriteLine($"\nResto: {resultado}");
                    }
                    break;

                case 6:
                    Console.Write("Digite um número: ");
                    num1 = double.Parse(Console.ReadLine());
                    if (num1 < 0)
                        Console.WriteLine("\nErro! Não existe raiz de número negativo.");
                    else
                    {
                        resultado = Math.Sqrt(num1);
                        Console.WriteLine($"\nRaiz quadrada: {resultado}");
                    }
                    break;

                case 7:
                    Console.WriteLine("Encerrando o programa...");
                    break;

                default:
                    Console.WriteLine("Opção inválida! Tente de novo.");
                    break;
            }

            //Retorna ao menu se não for sair
            if (opcao != 7)
            {
                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey();
            }

        } while (opcao != 7);
    }
}

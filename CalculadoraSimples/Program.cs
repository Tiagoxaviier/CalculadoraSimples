using System;


using System;

class CalculadoraSimples
{
    static void Main()
    {
        Console.WriteLine("====================");
        Console.WriteLine(" Calculadora Simples");
        Console.WriteLine("====================");

        double resultado = 0;
        string sair = "n";

        do
        {
            Console.WriteLine("\nEscolha a Operação Para a Sua Conta:");
            Console.WriteLine("1 - Adição");
            Console.WriteLine("2 - Subtração");
            Console.WriteLine("3 - Multiplicação");
            Console.WriteLine("4 - Divisão");
            Console.WriteLine("5 - Módulo");
            Console.WriteLine("6 - Raiz Quadrada");
            Console.WriteLine("7 - Sair");
            Console.Write("Digite a Operação: ");

            string operacao = Console.ReadLine();

            switch (operacao)
            {
                case "1":
                    Console.Write("\nDigite o primeiro número: ");
                    double n1 = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    double n2 = Convert.ToDouble(Console.ReadLine());
                    resultado = n1 + n2;
                    Console.WriteLine($"\nResultado da Adição: {resultado}");
                    break;

                case "2":
                    Console.Write("\nDigite o primeiro número: ");
                    n1 = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    n2 = Convert.ToDouble(Console.ReadLine());
                    resultado = n1 - n2;
                    Console.WriteLine($"\nResultado da Subtração: {resultado}");
                    break;

                case "3":
                    Console.Write("\nDigite o primeiro número: ");
                    n1 = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    n2 = Convert.ToDouble(Console.ReadLine());
                    resultado = n1 * n2;
                    Console.WriteLine($"\nResultado da Multiplicação: {resultado}");
                    break;

                case "4":
                    Console.Write("\nDigite o primeiro número: ");
                    n1 = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    n2 = Convert.ToDouble(Console.ReadLine());

                    // Tratamento de divisão por zero 
                    switch (n2)
                    {
                        case 0:
                            Console.WriteLine("\n❌ Erro: Divisão por zero não é permitida!");
                            break;
                        default:
                            resultado = n1 / n2;
                            Console.WriteLine($"\nResultado da Divisão: {resultado}");
                            break;
                    }
                    break;

                case "5":
                    Console.Write("\nDigite o primeiro número: ");
                    n1 = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Digite o segundo número: ");
                    n2 = Convert.ToDouble(Console.ReadLine());

                    // Tratamento de módulo por zero 
                    switch (n2)
                    {
                        case 0:
                            Console.WriteLine("\n❌ Erro: Não é possível calcular módulo por zero!");
                            break;
                        default:
                            resultado = n1 % n2;
                            Console.WriteLine($"\nResultado do Módulo: {resultado}");
                            break;
                    }
                    break;

                case "6":
                    Console.Write("\nDigite o número: ");
                    double num = Convert.ToDouble(Console.ReadLine());

                    // Raiz quadrada 
                    switch (num < 0)
                    {
                        case true:
                            Console.WriteLine("\n❌ Erro: Não é possível calcular raiz quadrada de número negativo!");
                            break;
                        case false:
                            resultado = Math.Sqrt(num);
                            Console.WriteLine($"\nResultado da Raiz Quadrada: {resultado}");
                            break;
                    }
                    break;

                case "7":
                    Console.WriteLine("\nEncerrando o programa... Até logo!");
                    sair = "s";
                    break;

                default:
                    Console.WriteLine("\n❌ Opção inválida! Digite um número de 1 a 7.");
                    break;
            }

            // Controle de repetição 
            switch (sair)
            {
                case "s":
                    break;
                default:
                    Console.WriteLine("\nPressione qualquer tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                    Console.WriteLine("====================");
                    Console.WriteLine(" Calculadora Simples");
                    Console.WriteLine("====================");
                    break;
            }

        } while (sair != "s");
    }
}
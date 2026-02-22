using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8; // garante acentuação correta no console

        Console.Write("Digite seu nome: ");
        string nome = Console.ReadLine() ?? "";

        int anoAtual = DateTime.Now.Year;
        

        while (true)
        {
            int tentativas = 0;
            

            while (true)
            {
                Console.WriteLine("\nEscolha uma opção:");
                Console.WriteLine("1 - Descobrir sua idade");
                Console.WriteLine("2 - Descobrir seu ano de nascimento");
                Console.Write("Digite sua escolha: ");

                if (!int.TryParse(Console.ReadLine(), out int escolha))
                {
                    escolha = -1;
                }

                switch (escolha)
                {

                    case 1:
                        int idade = 0;
                        Console.Write("Digite seu ano de nascimento: ");
                        if (int.TryParse(Console.ReadLine(), out int anoNascimento))
                        {
                            idade = anoAtual - anoNascimento;
                            Console.WriteLine($"{nome}, sua idade é {idade} anos");
                        }
                        else
                        {
                            Console.WriteLine("Entrada inválida.");
                        }
                        break;

                    case 2:
                        
                        Console.Write("Digite sua idade: ");
                        if (int.TryParse(Console.ReadLine(), out idade))
                        {
                            anoNascimento = anoAtual - idade;
                            Console.WriteLine($"{nome}, seu ano de nascimento é {anoNascimento}");
                        }
                        else
                        {
                            Console.WriteLine("Entrada inválida.");
                        }
                        break;

                    default:
                        tentativas++;
                        Console.WriteLine($"Opção inválida! ({tentativas}/3)");
                        if (tentativas >= 3)
                        {
                            Console.WriteLine("Número máximo de tentativas atingido. Encerrando aplicação.");
                            return; // encerra o programa
                        }
                        continue; // volta ao loop interno
                }

                break; // sai do loop interno após execução válida
            }

            Console.WriteLine("\nDeseja realizar uma nova consulta?");
            Console.WriteLine("1 - Sim");
            Console.WriteLine("2 - Não (encerrar)");
            Console.Write("Digite sua escolha: ");

            if (!int.TryParse(Console.ReadLine(), out int repetir) || repetir != 1)
            {
                Console.WriteLine("Encerrando aplicação. Até logo!");
                return; // encerra o programa
            }
        }
    }
}
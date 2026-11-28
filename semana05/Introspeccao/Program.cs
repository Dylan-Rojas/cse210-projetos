using System;

class Program
{
    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.WriteLine("Menu de Atividades");
            Console.WriteLine("1. Respiração");
            Console.WriteLine("2. Reflexão");
            Console.WriteLine("3. Listagem");
            Console.WriteLine("4. Sair");
            Console.Write("\nEscolha uma opção: ");

            string option = Console.ReadLine();

            switch (option)
            {
                case "1":
                    new BreathingActivity().Run();
                    break;

                case "2":
                    new ReflectionActivity().Run();
                    break;

                case "3":
                    new ListingActivity().Run();
                    break;

                case "4":
                    running = false;
                    break;
            }

            if (running)
            {
                Console.WriteLine("\nPressione ENTER para continuar :) ...");
                Console.ReadLine();
            }
        }
    }
}
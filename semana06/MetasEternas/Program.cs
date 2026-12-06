using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Meta> metas = new List<Meta>();
        int pontuacao = 0;
        int opcao = 0;

        while (opcao != 5)
        {
            Console.Clear();

            Console.WriteLine("=== PROGRAMA DE METAS ETERNAS ===");
            Console.WriteLine($"Pontuação Atual: {pontuacao}");
            Console.WriteLine();

            Console.WriteLine("1. Criar Meta");
            Console.WriteLine("2. Listar Metas");
            Console.WriteLine("3. Registrar Evento");
            Console.WriteLine("4. Mostrar Pontuação");
            Console.WriteLine("5. Sair");

            Console.Write("\nEscolha uma opção: ");

            int.TryParse(Console.ReadLine(), out opcao);

            switch (opcao)
            {
                case 1:
                    CriarMeta(metas);
                    break;

                case 2:
                    MostrarMetas(metas);
                    break;

                case 3:
                    pontuacao += RegistrarMeta(metas);
                    break;

                case 4:
                    Console.WriteLine($"\nPontuação Total: {pontuacao}");
                    break;

                case 5:
                    Console.WriteLine("\nPrograma encerrado.");
                    break;

                default:
                    Console.WriteLine("\nOpção inválida.");
                    break;
            }

            if (opcao != 5)
            {
                Console.WriteLine("\nPressione ENTER para continuar...");
                Console.ReadLine();
            }
        }
    }

    static void CriarMeta(List<Meta> metas)
    {
        Console.WriteLine("\nTipos de Meta:");
        Console.WriteLine("1. Meta Simples");
        Console.WriteLine("2. Meta Eterna");
        Console.WriteLine("3. Meta Checklist");

        Console.Write("\nEscolha o tipo: ");
        int.TryParse(Console.ReadLine(), out int tipo);

        Console.Write("Nome: ");
        string nome = Console.ReadLine();

        Console.Write("Descrição: ");
        string descricao = Console.ReadLine();

        Console.Write("Pontos: ");
        int.TryParse(Console.ReadLine(), out int pontos);

        switch (tipo)
        {
            case 1:
                metas.Add(new MetaSimples(nome, descricao, pontos));
                break;

            case 2:
                metas.Add(new MetaEterna(nome, descricao, pontos));
                break;

            case 3:
                Console.Write("Quantidade necessária: ");
                int.TryParse(Console.ReadLine(), out int quantidade);

                Console.Write("Bônus: ");
                int.TryParse(Console.ReadLine(), out int bonus);

                metas.Add(
                    new MetaChecklist(
                        nome,
                        descricao,
                        pontos,
                        quantidade,
                        bonus));
                break;

            default:
                Console.WriteLine("Tipo inválido.");
                break;
        }
    }

    static void MostrarMetas(List<Meta> metas)
    {
        Console.WriteLine("\n=== LISTA DE METAS ===");

        if (metas.Count == 0)
        {
            Console.WriteLine("Nenhuma meta cadastrada.");
            return;
        }

        for (int i = 0; i < metas.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {metas[i].ObterStatus()} {metas[i].ObterNome()}");
        }
    }

    static int RegistrarMeta(List<Meta> metas)
    {
        if (metas.Count == 0)
        {
            Console.WriteLine("Nenhuma meta cadastrada.");
            return 0;
        }

        MostrarMetas(metas);

        Console.Write("\nEscolha a meta: ");
        int.TryParse(Console.ReadLine(), out int escolha);

        escolha--;

        if (escolha < 0 || escolha >= metas.Count)
        {
            Console.WriteLine("Meta inválida.");
            return 0;
        }

        int pontosGanhos = metas[escolha].RegistrarEvento();

        Console.WriteLine($"\nVocê ganhou {pontosGanhos} pontos!");

        return pontosGanhos;
    }
}
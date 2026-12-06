using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Goal> goals = new List<Goal>();
        int score = 0;
        int option = 0;

        while (option != 5)
        {
            Console.WriteLine();
            Console.WriteLine($"Pontuação: {score}");
            Console.WriteLine();
            Console.WriteLine("1. Criar Meta");
            Console.WriteLine("2. Listar Metas");
            Console.WriteLine("3. Registrar Evento");
            Console.WriteLine("4. Mostrar Pontuação");
            Console.WriteLine("5. Sair");

            Console.Write("Escolha uma opção: ");
            option = int.Parse(Console.ReadLine());

            switch (option)
            {
                case 1:
                    CreateGoal(goals);
                    break;

                case 2:
                    ShowGoals(goals);
                    break;

                case 3:
                    score += RecordGoal(goals);
                    break;

                case 4:
                    Console.WriteLine($"Pontuação Total: {score}");
                    break;
            }
        }
    }

    static void CreateGoal(List<Goal> goals)
    {
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");

        Console.Write("Tipo: ");
        int type = int.Parse(Console.ReadLine());

        Console.Write("Nome: ");
        string name = Console.ReadLine();

        Console.Write("Descrição: ");
        string description = Console.ReadLine();

        Console.Write("Pontos: ");
        int points = int.Parse(Console.ReadLine());

        if (type == 1)
        {
            goals.Add(new SimpleGoal(name, description, points));
        }
        else if (type == 2)
        {
            goals.Add(new EternalGoal(name, description, points));
        }
        else if (type == 3)
        {
            Console.Write("Quantas vezes precisa completar? ");
            int target = int.Parse(Console.ReadLine());

            Console.Write("Bônus: ");
            int bonus = int.Parse(Console.ReadLine());

            goals.Add(
                new ChecklistGoal(
                    name,
                    description,
                    points,
                    target,
                    bonus));
        }
    }

    static void ShowGoals(List<Goal> goals)
    {
        Console.WriteLine();

        for (int i = 0; i < goals.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {goals[i].GetStatus()} {goals[i].GetName()}");
        }
    }

    static int RecordGoal(List<Goal> goals)
    {
        ShowGoals(goals);

        Console.Write("Qual meta foi concluída? ");
        int choice = int.Parse(Console.ReadLine()) - 1;

        int points = goals[choice].RecordEvent();

        Console.WriteLine($"Você ganhou {points} pontos!");

        return points;
    }
}
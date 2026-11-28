using System;
using System.Collections.Generic;

public class ListingActivity : Activity
{
    private string[] _prompts =
    {
        "Quem são as pessoas que você aprecia?",
        "Quais são seus pontos fortes?",
        "Quem você ajudou esta semana?"
    };

    public ListingActivity()
        : base(
            "Atividade de Listagem",
            "Liste o máximo possível de itens relacionados ao tema.")
    {
    }

    public void Run()
    {
        StartMessage();

        Random random = new Random();

        Console.WriteLine("\nPense sobre:");
        Console.WriteLine(_prompts[random.Next(_prompts.Length)]);

        Console.WriteLine("\nComeçando em...");
        ShowCountdown(5);

        List<string> items = new List<string>();

        DateTime endTime = DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            items.Add(Console.ReadLine());
        }

        Console.WriteLine(
            $"\nVocê listou {items.Count} itens.");

        EndMessage();
    }
}
using System;

public class ReflectionActivity : Activity
{
    private string[] _prompts =
    {
        "Pense em uma ocasião em que ajudou alguém.",
        "Pense em uma ocasião em que fez algo difícil.",
        "Pense em uma ocasião em que demonstrou coragem."
    };

    private string[] _questions =
    {
        "Por que essa experiência foi importante?",
        "O que você aprendeu com ela?",
        "Como você se sentiu ao final?",
        "O que faria diferente?"
    };

    public ReflectionActivity()
        : base(
            "Atividade de Reflexão",
            "Esta atividade ajuda você a refletir sobre experiências positivas.")
    {
    }

    public void Run()
    {
        StartMessage();

        Random random = new Random();

        Console.WriteLine("\nConsidere o seguinte:");
        Console.WriteLine(_prompts[random.Next(_prompts.Length)]);

        Console.WriteLine("\nReflita sobre as perguntas abaixo:");

        DateTime endTime = DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            Console.WriteLine(
                $"\n> {_questions[random.Next(_questions.Length)]}");
            ShowSpinner(5);
        }

        EndMessage();
    }
}
using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Atividade de Respiração",
            "Esta atividade ajudará você a relaxar respirando lento e profundamente.")
    {
    }

    public void Run()
    {
        StartMessage();

        int elapsed = 0;

        while (elapsed < _duration)
        {
            Console.Write("\nInspire... ");
            ShowCountdown(4);
            elapsed += 4;

            if (elapsed >= _duration)
                break;

            Console.Write("\nExpire... ");
            ShowCountdown(4);
            elapsed += 4;
        }

        EndMessage();
    }
}
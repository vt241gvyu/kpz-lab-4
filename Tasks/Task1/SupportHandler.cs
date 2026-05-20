namespace Lab4.Tasks.Task1;

abstract class SupportHandler
{
    private SupportHandler? _next;

    public SupportHandler SetNext(SupportHandler next)
    {
        _next = next;
        return next;
    }

    public bool Handle()
    {
        if (AskQuestion())
        {
            PrintResult();
            return true;
        }

        return _next?.Handle() ?? false;
    }

    protected abstract bool AskQuestion();

    protected abstract void PrintResult();

    protected static bool ReadYesNo(string question)
    {
        while (true)
        {
            Console.WriteLine(question);
            Console.Write("1 - так, 2 - ні: ");
            string? answer = Console.ReadLine();

            if (answer == "1")
            {
                return true;
            }

            if (answer == "2")
            {
                return false;
            }

            Console.WriteLine("Невірний варіант. Спробуйте ще раз.");
        }
    }
}

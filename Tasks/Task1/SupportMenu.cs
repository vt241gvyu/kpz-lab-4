namespace Lab4.Tasks.Task1;

class SupportMenu
{
    private readonly SupportHandler _chain;

    public SupportMenu()
    {
        _chain = new AccountSupportHandler();
        _chain
            .SetNext(new BillingSupportHandler())
            .SetNext(new TechnicalSupportHandler())
            .SetNext(new ManagerSupportHandler());
    }

    public void Start()
    {
        bool handled = false;

        while (!handled)
        {
            Console.WriteLine("Відповідайте на питання меню, щоб підібрати потрібний рівень підтримки.");
            handled = _chain.Handle();

            if (!handled)
            {
                Console.WriteLine("Не вдалося визначити рівень підтримки. Меню буде повторено.");
                Console.WriteLine();
            }
        }
    }
}

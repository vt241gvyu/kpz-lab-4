namespace Lab4.Tasks.Task1;

class AccountSupportHandler : SupportHandler
{
    protected override bool AskQuestion()
    {
        return ReadYesNo("У вас проблема з входом, паролем або обліковим записом?");
    }

    protected override void PrintResult()
    {
        Console.WriteLine("Вас направлено до 1 рівня підтримки: облікові записи.");
    }
}

class BillingSupportHandler : SupportHandler
{
    protected override bool AskQuestion()
    {
        return ReadYesNo("Питання стосується оплати, рахунку або тарифу?");
    }

    protected override void PrintResult()
    {
        Console.WriteLine("Вас направлено до 2 рівня підтримки: фінансовий відділ.");
    }
}

class TechnicalSupportHandler : SupportHandler
{
    protected override bool AskQuestion()
    {
        return ReadYesNo("У вас технічний збій у роботі сервісу?");
    }

    protected override void PrintResult()
    {
        Console.WriteLine("Вас направлено до 3 рівня підтримки: технічні спеціалісти.");
    }
}

class ManagerSupportHandler : SupportHandler
{
    protected override bool AskQuestion()
    {
        return ReadYesNo("Потрібне рішення менеджера або розгляд скарги?");
    }

    protected override void PrintResult()
    {
        Console.WriteLine("Вас направлено до 4 рівня підтримки: менеджер.");
    }
}

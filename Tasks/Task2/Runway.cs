namespace Lab4.Tasks.Task2;

class Runway
{
    private CommandCentre? _commandCentre;

    public Guid Id { get; } = Guid.NewGuid();

    public void SetCommandCentre(CommandCentre commandCentre)
    {
        _commandCentre = commandCentre;
    }

    public bool CheckIsActive()
    {
        return GetCommandCentre().IsRunwayBusy(this);
    }

    public void HighLightRed()
    {
        Console.WriteLine($"Runway {Id} is busy!");
    }

    public void HighLightGreen()
    {
        Console.WriteLine($"Runway {Id} is free!");
    }

    private CommandCentre GetCommandCentre()
    {
        if (_commandCentre == null)
        {
            throw new InvalidOperationException($"Runway {Id} is not registered in command centre.");
        }

        return _commandCentre;
    }
}

namespace Lab4.Tasks.Task2;

class Aircraft
{
    private CommandCentre? _commandCentre;

    public string Name { get; }
    public bool IsTakingOff { get; private set; }

    public Aircraft(string name)
    {
        Name = name;
    }

    public void SetCommandCentre(CommandCentre commandCentre)
    {
        _commandCentre = commandCentre;
    }

    public void Land()
    {
        Console.WriteLine($"Aircraft {Name} is landing.");
        GetCommandCentre().Land(this);
    }

    public void TakeOff()
    {
        Console.WriteLine($"Aircraft {Name} is taking off.");
        IsTakingOff = true;
        GetCommandCentre().TakeOff(this);
        IsTakingOff = false;
    }

    private CommandCentre GetCommandCentre()
    {
        if (_commandCentre == null)
        {
            throw new InvalidOperationException($"Aircraft {Name} is not registered in command centre.");
        }

        return _commandCentre;
    }
}

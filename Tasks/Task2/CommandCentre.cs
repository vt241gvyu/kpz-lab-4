namespace Lab4.Tasks.Task2;

class CommandCentre
{
    private readonly List<Runway> _runways = new();
    private readonly List<Aircraft> _aircraft = new();
    private readonly Dictionary<Runway, Aircraft?> _runwayOccupancy = new();

    public CommandCentre(IEnumerable<Runway> runways, IEnumerable<Aircraft> aircraft)
    {
        _runways.AddRange(runways);
        _aircraft.AddRange(aircraft);

        foreach (Runway runway in _runways)
        {
            runway.SetCommandCentre(this);
            _runwayOccupancy[runway] = null;
        }

        foreach (Aircraft item in _aircraft)
        {
            item.SetCommandCentre(this);
        }
    }

    public void Land(Aircraft aircraft)
    {
        Console.WriteLine("Checking runway.");
        Runway? freeRunway = _runways.FirstOrDefault(runway => _runwayOccupancy[runway] == null);

        if (freeRunway == null)
        {
            Console.WriteLine("Could not land, all runways are busy.");
            return;
        }

        _runwayOccupancy[freeRunway] = aircraft;
        Console.WriteLine($"Aircraft {aircraft.Name} has landed.");
        freeRunway.HighLightRed();
    }

    public void TakeOff(Aircraft aircraft)
    {
        Runway? runway = _runwayOccupancy
            .FirstOrDefault(pair => pair.Value == aircraft)
            .Key;

        if (runway == null)
        {
            Console.WriteLine($"Aircraft {aircraft.Name} is not on a runway.");
            return;
        }

        _runwayOccupancy[runway] = null;
        runway.HighLightGreen();
        Console.WriteLine($"Aircraft {aircraft.Name} has took off.");
    }

    public bool IsRunwayBusy(Runway runway)
    {
        return _runwayOccupancy.ContainsKey(runway) && _runwayOccupancy[runway] != null;
    }
}

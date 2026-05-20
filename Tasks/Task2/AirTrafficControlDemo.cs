namespace Lab4.Tasks.Task2;

static class AirTrafficControlDemo
{
    public static void Run()
    {
        Runway runway1 = new();
        Runway runway2 = new();

        Aircraft boeing = new("Boeing 737");
        Aircraft airbus = new("Airbus A320");
        Aircraft embraer = new("Embraer 190");

        _ = new CommandCentre(
            new[] { runway1, runway2 },
            new[] { boeing, airbus, embraer });

        boeing.Land();
        airbus.Land();
        embraer.Land();
        boeing.TakeOff();
        embraer.Land();
    }
}

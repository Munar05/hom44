namespace TransportFactoryApp.Vehicles;

public class Motorcycle : IVehicle
{
    private string Type { get; }
    private int EngineVolume { get; }

    public Motorcycle(string type, int engineVolume)
    {
        Type = type;
        EngineVolume = engineVolume;
    }

    public void Drive() => Console.WriteLine($"{Type} motorcycle with {EngineVolume}cc engine is driving.");
    public void Refuel() => Console.WriteLine($"{Type} motorcycle refueled.");
}

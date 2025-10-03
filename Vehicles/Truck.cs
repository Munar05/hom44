namespace TransportFactoryApp.Vehicles;

public class Truck : IVehicle
{
    private int Capacity { get; }
    private int Axles { get; }

    public Truck(int capacity, int axles)
    {
        Capacity = capacity;
        Axles = axles;
    }

    public void Drive() => Console.WriteLine($"Truck with capacity {Capacity} tons and {Axles} axles is driving.");
    public void Refuel() => Console.WriteLine($"Truck with capacity {Capacity} tons refueled.");
}

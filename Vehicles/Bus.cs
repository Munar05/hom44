namespace TransportFactoryApp.Vehicles;

public class Bus : IVehicle
{
    private int Seats { get; }

    public Bus(int seats)
    {
        Seats = seats;
    }

    public void Drive() => Console.WriteLine($"Bus with {Seats} seats is driving.");
    public void Refuel() => Console.WriteLine("Bus refueled.");
}

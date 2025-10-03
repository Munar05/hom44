using TransportFactoryApp.Vehicles;

namespace TransportFactoryApp.Factories;

public class BusFactory : VehicleFactory
{
    private int _seats;

    public BusFactory(int seats)
    {
        _seats = seats;
    }

    public override IVehicle CreateVehicle() => new Bus(_seats);
}

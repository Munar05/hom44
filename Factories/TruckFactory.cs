using TransportFactoryApp.Vehicles;

namespace TransportFactoryApp.Factories;

public class TruckFactory : VehicleFactory
{
    private int _capacity;
    private int _axles;

    public TruckFactory(int capacity, int axles)
    {
        _capacity = capacity;
        _axles = axles;
    }

    public override IVehicle CreateVehicle() => new Truck(_capacity, _axles);
}

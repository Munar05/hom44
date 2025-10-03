using TransportFactoryApp.Vehicles;

namespace TransportFactoryApp.Factories;

public class MotorcycleFactory : VehicleFactory
{
    private string _type;
    private int _engineVolume;

    public MotorcycleFactory(string type, int engineVolume)
    {
        _type = type;
        _engineVolume = engineVolume;
    }

    public override IVehicle CreateVehicle() => new Motorcycle(_type, _engineVolume);
}

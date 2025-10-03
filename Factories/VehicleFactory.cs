using TransportFactoryApp.Vehicles;

namespace TransportFactoryApp.Factories;

public abstract class VehicleFactory
{
    public abstract IVehicle CreateVehicle();
}

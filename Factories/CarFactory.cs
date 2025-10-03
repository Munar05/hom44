using TransportFactoryApp.Vehicles;

namespace TransportFactoryApp.Factories;

public class CarFactory : VehicleFactory
{
    private string _brand;
    private string _model;
    private string _fuelType;

    public CarFactory(string brand, string model, string fuelType)
    {
        _brand = brand;
        _model = model;
        _fuelType = fuelType;
    }

    public override IVehicle CreateVehicle() => new Car(_brand, _model, _fuelType);
}

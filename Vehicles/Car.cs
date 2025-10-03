namespace TransportFactoryApp.Vehicles;

public class Car : IVehicle
{
    private string Brand { get; }
    private string Model { get; }
    private string FuelType { get; }

    public Car(string brand, string model, string fuelType)
    {
        Brand = brand;
        Model = model;
        FuelType = fuelType;
    }

    public void Drive() => Console.WriteLine($"Car {Brand} {Model} is driving.");
    public void Refuel() => Console.WriteLine($"Car {Brand} {Model} refueled with {FuelType}.");
}

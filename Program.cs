using TransportFactoryApp.Factories;
using TransportFactoryApp.Vehicles;

class Program
{
    static void Main()
    {
        Console.WriteLine("Выберите тип транспорта (car, motorcycle, truck, bus):");
        string choice = Console.ReadLine()?.ToLower() ?? "";

        VehicleFactory factory;

        switch (choice)
        {
            case "car":
                Console.Write("Введите марку: ");
                string brand = Console.ReadLine() ?? "DefaultBrand";

                Console.Write("Введите модель: ");
                string model = Console.ReadLine() ?? "DefaultModel";

                Console.Write("Введите тип топлива: ");
                string fuel = Console.ReadLine() ?? "Petrol";

                factory = new CarFactory(brand, model, fuel);
                break;

            case "motorcycle":
                Console.Write("Введите тип мотоцикла: ");
                string type = Console.ReadLine() ?? "Sport";

                Console.Write("Введите объем двигателя: ");
                int volume = int.Parse(Console.ReadLine() ?? "600");

                factory = new MotorcycleFactory(type, volume);
                break;

            case "truck":
                Console.Write("Введите грузоподъемность (тонн): ");
                int capacity = int.Parse(Console.ReadLine() ?? "10");

                Console.Write("Введите количество осей: ");
                int axles = int.Parse(Console.ReadLine() ?? "4");

                factory = new TruckFactory(capacity, axles);
                break;

            case "bus":
                Console.Write("Введите количество мест: ");
                int seats = int.Parse(Console.ReadLine() ?? "40");

                factory = new BusFactory(seats);
                break;

            default:
                Console.WriteLine("Неизвестный тип транспорта!");
                return;
        }

        IVehicle vehicle = factory.CreateVehicle();
        vehicle.Drive();
        vehicle.Refuel();
    }
}

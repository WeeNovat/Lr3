using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

// Інтерфейс для керування транспортним засобом
public interface IDriveable
{
    void Move();
    void Stop();
    void ChangeLane(int newLane);
    bool CanMove();
}

// Клас Дорога
public class Road
{
    public string Name { get; private set; }
    public double Length { get; private set; } // у метрах
    public double Width { get; private set; } // у метрах
    public int Lanes { get; private set; }
    public int CurrentTrafficLevel { get; private set; } // 1-10
    public int SpeedLimit { get; private set; } // км/год
    public bool HasTrafficLight { get; private set; }
    public TrafficLightState TrafficLightState { get; set; }

    public Road(string name, double length, double width, int lanes, int speedLimit, bool hasTrafficLight = false)
    {
        Name = name;
        Length = length;
        Width = width;
        Lanes = lanes;
        SpeedLimit = speedLimit;
        HasTrafficLight = hasTrafficLight;
        CurrentTrafficLevel = 1;
        TrafficLightState = TrafficLightState.Green;
    }

    public void UpdateTrafficLevel(int level)
    {
        CurrentTrafficLevel = Math.Clamp(level, 1, 10);
    }

    public double CalculateTrafficSpeed()
    {
        double trafficFactor = 1.0 - (CurrentTrafficLevel - 1) * 0.08;
        return SpeedLimit * trafficFactor;
    }

    public bool IsCongested => CurrentTrafficLevel >= 8;
}

// Стан світлофора
public enum TrafficLightState
{
    Red,
    Yellow,
    Green
}

// Клас Транспортний засіб
public abstract class Vehicle : IDriveable
{
    public string LicensePlate { get; protected set; }
    public double Speed { get; protected set; } // км/год
    public double Size { get; protected set; } // у метрах
    public string Type { get; protected set; }
    public int CurrentLane { get; protected set; }
    public double Position { get; protected set; } // позиція на дорозі у метрах
    public bool IsMoving { get; protected set; }
    public Road CurrentRoad { get; protected set; }

    protected Vehicle(string licensePlate, double speed, double size, string type)
    {
        LicensePlate = licensePlate;
        Speed = speed;
        Size = size;
        Type = type;
        CurrentLane = 1;
        Position = 0;
        IsMoving = false;
    }

    public virtual void Move()
    {
        if (CanMove() && CurrentRoad != null)
        {
            IsMoving = true;

            // Врахування обмеження швидкості та трафіку
            double maxSpeed = Math.Min(Speed, CurrentRoad.CalculateTrafficSpeed());
            double distance = maxSpeed / 3.6; // переведення в м/с

            Position += distance;

            Console.WriteLine($"{Type} {LicensePlate} рухається по {CurrentRoad.Name} зі швидкістю {maxSpeed:F1} км/год, позиція: {Position:F1} м");
        }
    }

    public virtual void Stop()
    {
        IsMoving = false;
        Console.WriteLine($"{Type} {LicensePlate} зупинився");
    }

    public virtual void ChangeLane(int newLane)
    {
        if (newLane >= 1 && newLane <= CurrentRoad.Lanes)
        {
            CurrentLane = newLane;
            Console.WriteLine($"{Type} {LicensePlate} змінив смугу на {newLane}");
        }
    }

    public virtual bool CanMove()
    {
        return CurrentRoad != null &&
               !CurrentRoad.IsCongested &&
               (!CurrentRoad.HasTrafficLight || CurrentRoad.TrafficLightState != TrafficLightState.Red);
    }

    public void AssignToRoad(Road road)
    {
        CurrentRoad = road;
        Position = 0;
    }

    public bool HasReachedEnd => CurrentRoad != null && Position >= CurrentRoad.Length;
}

// Конкретні типи транспортних засобів
public class Car : Vehicle
{
    public int Passengers { get; private set; }

    public Car(string licensePlate, double speed, int passengers)
        : base(licensePlate, speed, 4.5, "Автомобіль")
    {
        Passengers = passengers;
    }
}

public class Truck : Vehicle
{
    public double CargoWeight { get; private set; }

    public Truck(string licensePlate, double speed, double cargoWeight)
        : base(licensePlate, speed, 12.0, "Вантажівка")
    {
        CargoWeight = cargoWeight;
        Speed = speed * 0.8; // Вантажівки їдуть повільніше
    }
}

public class Bus : Vehicle
{
    public int Capacity { get; private set; }

    public Bus(string licensePlate, double speed, int capacity)
        : base(licensePlate, speed, 10.0, "Автобус")
    {
        Capacity = capacity;
    }
}

// Клас для симуляції перехрестя
public class Intersection
{
    public string Name { get; private set; }
    public List<Road> ConnectedRoads { get; private set; }
    public TrafficLightController TrafficLightController { get; private set; }

    public Intersection(string name)
    {
        Name = name;
        ConnectedRoads = new List<Road>();
        TrafficLightController = new TrafficLightController();
    }

    public void AddRoad(Road road)
    {
        if (!ConnectedRoads.Contains(road))
        {
            ConnectedRoads.Add(road);
            road.HasTrafficLight = true;
        }
    }

    public void SimulateTrafficFlow()
    {
        TrafficLightController.UpdateLights();

        Console.WriteLine($"\nПерехрестя {Name}:");
        foreach (var road in ConnectedRoads)
        {
            string lightState = road.TrafficLightState.ToString();
            Console.WriteLine($"  {road.Name}: світлофор {lightState}, трафік: {road.CurrentTrafficLevel}/10");
        }
    }
}

// Контролер світлофорів
public class TrafficLightController
{
    private int timer;
    private int currentGreenRoad;

    public TrafficLightController()
    {
        timer = 0;
        currentGreenRoad = 0;
    }

    public void UpdateLights()
    {
        timer++;

        // Зміна світлофора кожні 10 ітерацій
        if (timer % 10 == 0)
        {
            currentGreenRoad = (currentGreenRoad + 1) % 4;
        }
    }

    public void SetTrafficLights(List<Road> roads)
    {
        for (int i = 0; i < roads.Count; i++)
        {
            if (i == currentGreenRoad)
            {
                roads[i].TrafficLightState = TrafficLightState.Green;
            }
            else if ((i + 1) % roads.Count == currentGreenRoad || (i - 1 + roads.Count) % roads.Count == currentGreenRoad)
            {
                roads[i].TrafficLightState = TrafficLightState.Yellow;
            }
            else
            {
                roads[i].TrafficLightState = TrafficLightState.Red;
            }
        }
    }
}

// Клас Симуляція
public class TrafficSimulation
{
    private List<Road> roads;
    private List<Vehicle> vehicles;
    private List<Intersection> intersections;
    private Random random;
    private int simulationStep;

    public TrafficSimulation()
    {
        roads = new List<Road>();
        vehicles = new List<Vehicle>();
        intersections = new List<Intersection>();
        random = new Random();
        simulationStep = 0;
    }

    public void AddRoad(Road road)
    {
        roads.Add(road);
    }

    public void AddVehicle(Vehicle vehicle)
    {
        vehicles.Add(vehicle);

        // Призначення випадкової дороги
        if (roads.Any())
        {
            var randomRoad = roads[random.Next(roads.Count)];
            vehicle.AssignToRoad(randomRoad);
        }
    }

    public void AddIntersection(Intersection intersection)
    {
        intersections.Add(intersection);
    }

    public void SimulateStep()
    {
        simulationStep++;
        Console.WriteLine($"\n=== Крок симуляції {simulationStep} ===");

        // Оновлення рівня трафіку
        UpdateTrafficLevels();

        // Оновлення світлофорів на перехрестях
        foreach (var intersection in intersections)
        {
            intersection.TrafficLightController.SetTrafficLights(intersection.ConnectedRoads);
            intersection.SimulateTrafficFlow();
        }

        // Рух транспортних засобів
        SimulateVehicleMovement();

        // Оптимізація трафіку
        OptimizeTraffic();

        // Статистика
        PrintSimulationStatistics();
    }

    private void UpdateTrafficLevels()
    {
        foreach (var road in roads)
        {
            int vehiclesOnRoad = vehicles.Count(v => v.CurrentRoad == road && !v.HasReachedEnd);
            int trafficLevel = Math.Min(10, vehiclesOnRoad * 2);
            road.UpdateTrafficLevel(trafficLevel);
        }
    }

    private void SimulateVehicleMovement()
    {
        foreach (var vehicle in vehicles.Where(v => !v.HasReachedEnd))
        {
            if (vehicle.CanMove())
            {
                vehicle.Move();

                // Випадкова зміна смуги
                if (random.NextDouble() < 0.1)
                {
                    int newLane = Math.Clamp(vehicle.CurrentLane + random.Next(-1, 2), 1, vehicle.CurrentRoad.Lanes);
                    if (newLane != vehicle.CurrentLane)
                    {
                        vehicle.ChangeLane(newLane);
                    }
                }

                // Перевірка досягнення кінця дороги
                if (vehicle.HasReachedEnd)
                {
                    Console.WriteLine($"{vehicle.Type} {vehicle.LicensePlate} досяг кінця {vehicle.CurrentRoad.Name}");

                    // Призначення нової дороги
                    var availableRoads = roads.Where(r => r != vehicle.CurrentRoad).ToList();
                    if (availableRoads.Any())
                    {
                        var newRoad = availableRoads[random.Next(availableRoads.Count)];
                        vehicle.AssignToRoad(newRoad);
                        Console.WriteLine($"{vehicle.Type} {vehicle.LicensePlate} переїжджає на {newRoad.Name}");
                    }
                }
            }
            else
            {
                vehicle.Stop();
            }
        }
    }

    private void OptimizeTraffic()
    {
        Console.WriteLine("\n--- Оптимізація трафіку ---");

        foreach (var intersection in intersections)
        {
            var congestedRoads = intersection.ConnectedRoads.Where(r => r.IsCongested).ToList();

            if (congestedRoads.Any())
            {
                Console.WriteLine($"Перехрестя {intersection.Name}: виявлено затори на {congestedRoads.Count} дорогах");

                // Пришвидшення зміни світлофорів для розвантаження заторів
                intersection.TrafficLightController.SetTrafficLights(intersection.ConnectedRoads);
            }
        }

        // Рекомендації для водіїв
        var highlyCongestedRoads = roads.Where(r => r.CurrentTrafficLevel >= 9).ToList();
        foreach (var road in highlyCongestedRoads)
        {
            Console.WriteLine($"УВАГА: На дорозі {road.Name} сильний затор! Рекомендується об'їзд.");
        }
    }

    private void PrintSimulationStatistics()
    {
        Console.WriteLine($"\n--- Статистика симуляції ---");
        Console.WriteLine($"Загальна кількість транспортних засобів: {vehicles.Count}");
        Console.WriteLine($"Транспортні засоби в русі: {vehicles.Count(v => v.IsMoving && !v.HasReachedEnd)}");
        Console.WriteLine($"Затори на дорогах: {roads.Count(r => r.IsCongested)}");

        var averageSpeed = vehicles.Where(v => v.IsMoving).Average(v => v.Speed);
        Console.WriteLine($"Середня швидкість: {averageSpeed:F1} км/год");
    }

    public void RunSimulation(int steps)
    {
        for (int i = 0; i < steps; i++)
        {
            SimulateStep();

            if (i < steps - 1)
            {
                Thread.Sleep(1000); // Затримка для візуалізації
            }
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Симуляція міського трафіку");

            TrafficSimulation simulation = new TrafficSimulation();

            // Створення доріг
            var mainStreet = new Road("Головна вулиця", 1000, 15.0, 3, 60, true);
            var secondStreet = new Road("Друга вулиця", 800, 12.0, 2, 50, true);
            var highway = new Road("Шосе", 2000, 20.0, 4, 90);
            var residentialStreet = new Road("Житлова вулиця", 500, 8.0, 1, 40);

            simulation.AddRoad(mainStreet);
            simulation.AddRoad(secondStreet);
            simulation.AddRoad(highway);
            simulation.AddRoad(residentialStreet);

            // Створення перехрестя
            var centralIntersection = new Intersection("Центральне перехрестя");
            centralIntersection.AddRoad(mainStreet);
            centralIntersection.AddRoad(secondStreet);
            simulation.AddIntersection(centralIntersection);

            // Додавання транспортних засобів
            for (int i = 1; i <= 10; i++)
            {
                simulation.AddVehicle(new Car($"AB{i:000}CD", 70 + random.Next(-10, 11), random.Next(1, 5)));
            }

            for (int i = 1; i <= 3; i++)
            {
                simulation.AddVehicle(new Truck($"TR{i:000}CK", 60, random.Next(1000, 5001)));
            }

            for (int i = 1; i <= 2; i++)
            {
                simulation.AddVehicle(new Bus($"BS{i:000}US", 55, 40));
            }

            // Запуск симуляції
            simulation.RunSimulation(5);

            Console.WriteLine("\nСимуляція завершена!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Сталася помилка: {ex.Message}");
        }

        Console.WriteLine("\nНатисніть будь-яку клавішу для виходу...");
        Console.ReadKey();
    }

    private static Random random = new Random();
}
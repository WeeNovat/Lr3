using System;
using System.Collections.Generic;
using System.Linq;

public interface IConnectable
{
    void ConnectTo(Computer device);
    void DisconnectFrom(Computer device);
    void TransmitData(Computer receiver, string data);
    void ReceiveData(Computer sender, string data);
}

public abstract class Computer : IConnectable
{
    public string IPAddress { get; protected set; }
    public double Power { get; protected set; } 
    public string OS { get; protected set; }
    public bool IsConnected { get; protected set; }
    public List<Computer> ConnectedDevices { get; protected set; }

    protected Computer(string ipAddress, double power, string os)
    {
        IPAddress = ipAddress;
        Power = power;
        OS = os;
        ConnectedDevices = new List<Computer>();
        IsConnected = false;
    }

    public virtual void ConnectTo(Computer device)
    {
        if (!ConnectedDevices.Contains(device))
        {
            ConnectedDevices.Add(device);
            Console.WriteLine($"{GetType().Name} {IPAddress} підключився до {device.GetType().Name} {device.IPAddress}");
        }
    }

    public virtual void DisconnectFrom(Computer device)
    {
        if (ConnectedDevices.Contains(device))
        {
            ConnectedDevices.Remove(device);
            Console.WriteLine($"{GetType().Name} {IPAddress} відключився від {device.GetType().Name} {device.IPAddress}");
        }
    }

    public virtual void TransmitData(Computer receiver, string data)
    {
        if (ConnectedDevices.Contains(receiver))
        {
            Console.WriteLine($"{GetType().Name} {IPAddress} передає дані '{data}' до {receiver.GetType().Name} {receiver.IPAddress}");
            receiver.ReceiveData(this, data);
        }
        else
        {
            Console.WriteLine($"{GetType().Name} {IPAddress} не може передати дані: немає з'єднання з {receiver.IPAddress}");
        }
    }

    public virtual void ReceiveData(Computer sender, string data)
    {
        Console.WriteLine($"{GetType().Name} {IPAddress} отримав дані '{data}' від {sender.GetType().Name} {sender.IPAddress}");
    }

    public abstract void PerformTask();
}

public class Server : Computer
{
    public int MaxConnections { get; private set; }
    public int CurrentConnections => ConnectedDevices.Count;
    public List<string> Services { get; private set; }

    public Server(string ipAddress, double power, string os, int maxConnections, List<string> services)
        : base(ipAddress, power, os)
    {
        MaxConnections = maxConnections;
        Services = services;
    }

    public override void ConnectTo(Computer device)
    {
        if (CurrentConnections < MaxConnections)
        {
            base.ConnectTo(device);
            Console.WriteLine($"Сервер {IPAddress}: поточних підключень {CurrentConnections}/{MaxConnections}");
        }
        else
        {
            Console.WriteLine($"Сервер {IPAddress} не може прийняти більше підключень (досягнуто максимум {MaxConnections})");
        }
    }

    public override void PerformTask()
    {
        Console.WriteLine($"Сервер {IPAddress} обробляє запити, запущені сервіси: {string.Join(", ", Services)}");
    }

    public void RestartService(string service)
    {
        Console.WriteLine($"Сервер {IPAddress} перезапускає сервіс: {service}");
    }
}

public class Workstation : Computer
{
    public string User { get; private set; }
    public string Department { get; private set; }

    public Workstation(string ipAddress, double power, string os, string user, string department)
        : base(ipAddress, power, os)
    {
        User = user;
        Department = department;
    }

    public override void PerformTask()
    {
        Console.WriteLine($"Робоча станція {IPAddress} виконує завдання користувача {User} з відділу {Department}");
    }

    public void RunApplication(string appName)
    {
        Console.WriteLine($"Робоча станція {IPAddress} запускає додаток: {appName}");
    }
}

public class Router : Computer
{
    public List<string> RoutingTable { get; private set; }
    public string NetworkSegment { get; private set; }

    public Router(string ipAddress, double power, string os, string networkSegment)
        : base(ipAddress, power, os)
    {
        NetworkSegment = networkSegment;
        RoutingTable = new List<string>();
    }

    public override void TransmitData(Computer receiver, string data)
    {
        Console.WriteLine($"Маршрутизатор {IPAddress} аналізує маршрут до {receiver.IPAddress}");

        if (RoutingTable.Contains(receiver.IPAddress) || ConnectedDevices.Contains(receiver))
        {
            base.TransmitData(receiver, data);
        }
        else
        {
            Console.WriteLine($"Маршрутизатор {IPAddress}: маршрут до {receiver.IPAddress} не знайдено");
        }
    }

    public override void PerformTask()
    {
        Console.WriteLine($"Маршрутизатор {IPAddress} маршрутизує трафік у сегменті {NetworkSegment}");
    }

    public void UpdateRoutingTable(string route)
    {
        if (!RoutingTable.Contains(route))
        {
            RoutingTable.Add(route);
            Console.WriteLine($"Маршрутизатор {IPAddress} оновив таблицю маршрутизації: додано {route}");
        }
    }
}

public class Network
{
    private List<Computer> devices;
    private Random random;

    public Network()
    {
        devices = new List<Computer>();
        random = new Random();
    }

    public void AddDevice(Computer device)
    {
        devices.Add(device);
        Console.WriteLine($"Додано пристрій: {device.GetType().Name} {device.IPAddress}");
    }

    public void SimulateNetworkActivity()
    {
        Console.WriteLine("\n=== Симуляція мережевої активності ===");

        SimulateRandomConnections();

        SimulateDataTransmission();

        SimulateTasks();

        PrintNetworkStatistics();
    }

    private void SimulateRandomConnections()
    {
        Console.WriteLine("\n--- Підключення пристроїв ---");

        for (int i = 0; i < 3; i++)
        {
            var device1 = devices[random.Next(devices.Count)];
            var device2 = devices[random.Next(devices.Count)];

            if (device1 != device2)
            {
                device1.ConnectTo(device2);
            }
        }
    }

    private void SimulateDataTransmission()
    {
        Console.WriteLine("\n--- Передача даних ---");

        var connectedDevices = devices.Where(d => d.ConnectedDevices.Count > 0).ToList();

        foreach (var sender in connectedDevices)
        {
            if (sender.ConnectedDevices.Any())
            {
                var receiver = sender.ConnectedDevices[random.Next(sender.ConnectedDevices.Count)];
                string data = $"Повідомлення від {sender.IPAddress}";
                sender.TransmitData(receiver, data);
            }
        }
    }

    private void SimulateTasks()
    {
        Console.WriteLine("\n--- Виконання завдань ---");

        foreach (var device in devices)
        {
            device.PerformTask();
        }
    }

    private void PrintNetworkStatistics()
    {
        Console.WriteLine($"\n--- Статистика мережі ---");
        Console.WriteLine($"Загальна кількість пристроїв: {devices.Count}");
        Console.WriteLine($"Сервери: {devices.OfType<Server>().Count()}");
        Console.WriteLine($"Робочі станції: {devices.OfType<Workstation>().Count()}");
        Console.WriteLine($"Маршрутизатори: {devices.OfType<Router>().Count()}");

        int totalConnections = devices.Sum(d => d.ConnectedDevices.Count);
        Console.WriteLine($"Загальна кількість з'єднань: {totalConnections}");
    }

    public void DisconnectRandomDevices()
    {
        Console.WriteLine("\n--- Відключення пристроїв ---");

        var devicesWithConnections = devices.Where(d => d.ConnectedDevices.Count > 0).ToList();

        if (devicesWithConnections.Any())
        {
            var device = devicesWithConnections[random.Next(devicesWithConnections.Count)];
            var connectedDevice = device.ConnectedDevices[0];

            device.DisconnectFrom(connectedDevice);
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Симуляція комп'ютерної мережі");

            Network network = new Network();

            var webServer = new Server("192.168.1.10", 3.2, "Linux", 5, new List<string> { "HTTP", "FTP", "SSH" });
            var fileServer = new Server("192.168.1.20", 2.8, "Windows Server", 3, new List<string> { "SMB", "AFP" });

            var workstation1 = new Workstation("192.168.1.100", 2.4, "Windows 10", "Іван Петренко", "Розробка");
            var workstation2 = new Workstation("192.168.1.101", 2.6, "Windows 11", "Марія Коваленко", "Дизайн");
            var workstation3 = new Workstation("192.168.1.102", 2.2, "Ubuntu", "Олексій Сидоренко", "Тестування");

            var mainRouter = new Router("192.168.1.1", 1.8, "RouterOS", "192.168.1.0/24");
            var secondaryRouter = new Router("192.168.2.1", 1.6, "Cisco IOS", "192.168.2.0/24");

            network.AddDevice(webServer);
            network.AddDevice(fileServer);
            network.AddDevice(workstation1);
            network.AddDevice(workstation2);
            network.AddDevice(workstation3);
            network.AddDevice(mainRouter);
            network.AddDevice(secondaryRouter);

            mainRouter.UpdateRoutingTable("192.168.2.0/24");
            secondaryRouter.UpdateRoutingTable("192.168.1.0/24");

            for (int cycle = 1; cycle <= 3; cycle++)
            {
                Console.WriteLine($"\nЦикл симуляції {cycle}:");
                network.SimulateNetworkActivity();

                if (cycle == 2)
                {
                    network.DisconnectRandomDevices();
                }

                if (cycle < 3)
                {
                    Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
                    Console.ReadKey();
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Сталася помилка: {ex.Message}");
        }

        Console.WriteLine("\nСимуляція завершена. Натисніть будь-яку клавішу для виходу...");
        Console.ReadKey();
    }
}
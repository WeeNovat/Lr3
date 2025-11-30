using System;
using System.Collections.Generic;
using System.Linq;

public interface IReproducible
{
    void Reproduce();
    bool CanReproduce();
}

public interface IPredator
{
    void Hunt(LivingOrganism prey);
    bool CanHunt(LivingOrganism prey);
}

public abstract class LivingOrganism
{
    public double Energy { get; protected set; }
    public int Age { get; protected set; }
    public double Size { get; protected set; }
    public string Species { get; protected set; }
    public bool IsAlive => Energy > 0;

    protected LivingOrganism(double energy, int age, double size, string species)
    {
        Energy = energy;
        Age = age;
        Size = size;
        Species = species;
    }

    public virtual void Grow()
    {
        Age++;
        Size += 0.1;
        Energy -= 0.5;
    }

    public virtual void ConsumeEnergy(double amount)
    {
        Energy -= amount;
        if (Energy < 0) Energy = 0;
    }

    public virtual void GainEnergy(double amount)
    {
        Energy += amount;
    }

    public abstract void Live();
}

public class Animal : LivingOrganism, IReproducible, IPredator
{
    public double Speed { get; private set; }
    public string DietType { get; private set; }

    public Animal(double energy, int age, double size, string species, double speed, string dietType)
        : base(energy, age, size, species)
    {
        Speed = speed;
        DietType = dietType;
    }

    public override void Live()
    {
        ConsumeEnergy(1.0);
        Grow();

        if (Energy < 10)
        {
            Console.WriteLine($"{Species} шукає їжу...");
        }
    }

    public void Hunt(LivingOrganism prey)
    {
        if (CanHunt(prey))
        {
            double energyGained = prey.Size * 2;
            GainEnergy(energyGained);
            Console.WriteLine($"{Species} полював на {prey.Species} та отримав {energyGained:F1} енергії");
        }
    }

    public bool CanHunt(LivingOrganism prey)
    {
        return DietType != "herbivore" &&
               IsAlive && prey.IsAlive &&
               Speed > 2.0 &&
               Energy > 5.0 &&
               Size >= prey.Size * 0.5;
    }

    public void Reproduce()
    {
        if (CanReproduce())
        {
            Energy *= 0.7;
            Console.WriteLine($"{Species} розмножився!");
        }
    }

    public bool CanReproduce()
    {
        return IsAlive && Age >= 2 && Energy > 15.0;
    }

    public void Move()
    {
        ConsumeEnergy(0.5);
        Console.WriteLine($"{Species} рухається зі швидкістю {Speed:F1}");
    }
}

public class Plant : LivingOrganism, IReproducible
{
    public double GrowthRate { get; private set; }
    public bool IsFlowering { get; private set; }

    public Plant(double energy, int age, double size, string species, double growthRate, bool isFlowering)
        : base(energy, age, size, species)
    {
        GrowthRate = growthRate;
        IsFlowering = isFlowering;
    }

    public override void Live()
    {
        GainEnergy(2.0);
        Grow();

        if (Age % 5 == 0 && IsFlowering)
        {
            Console.WriteLine($"{Species} цвіте!");
        }
    }

    public override void Grow()
    {
        base.Grow();
        Size += GrowthRate;
    }

    public void Reproduce()
    {
        if (CanReproduce())
        {
            Energy *= 0.8;
            Console.WriteLine($"{Species} розсіює насіння!");
        }
    }

    public bool CanReproduce()
    {
        return IsAlive && Age >= 1 && Energy > 10.0 && (IsFlowering || Age % 3 == 0);
    }
}

public class Microorganism : LivingOrganism, IReproducible
{
    public double ReproductionRate { get; private set; }
    public string Habitat { get; private set; }

    public Microorganism(double energy, int age, double size, string species, double reproductionRate, string habitat)
        : base(energy, age, size, species)
    {
        ReproductionRate = reproductionRate;
        Habitat = habitat;
    }

    public override void Live()
    {
        GainEnergy(0.5);
        Grow();

        if (CanReproduce())
        {
            Reproduce();
        }
    }

    public override void Grow()
    {
        base.Grow();
        Age++;
    }

    public void Reproduce()
    {
        if (CanReproduce())
        {
            Energy *= 0.9;
            Console.WriteLine($"{Species} швидко розмножився!");
        }
    }

    public bool CanReproduce()
    {
        return IsAlive && Energy > 5.0 && Age % 2 == 0;
    }
}

public class Ecosystem
{
    private List<LivingOrganism> organisms;
    private Random random;

    public Ecosystem()
    {
        organisms = new List<LivingOrganism>();
        random = new Random();
    }

    public void AddOrganism(LivingOrganism organism)
    {
        organisms.Add(organism);
    }

    public void SimulateDay()
    {
        Console.WriteLine("\n=== Симуляція дня в екосистемі ===");

        foreach (var organism in organisms.ToList())
        {
            if (organism.IsAlive)
            {
                organism.Live();
            }
            else
            {
                Console.WriteLine($"{organism.Species} помер");
                organisms.Remove(organism);
            }
        }

        SimulateInteractions();

        SimulateReproduction();

        PrintStatistics();
    }

    private void SimulateInteractions()
    {
        var animals = organisms.OfType<Animal>().Where(a => a.IsAlive).ToList();

        foreach (var predator in animals.Where(a => a is IPredator))
        {
            var possiblePrey = organisms
                .Where(o => o != predator && o.IsAlive && predator.CanHunt(o))
                .ToList();

            if (possiblePrey.Any() && random.NextDouble() > 0.7)
            {
                var prey = possiblePrey[random.Next(possiblePrey.Count)];
                ((IPredator)predator).Hunt(prey);
            }
        }
    }

    private void SimulateReproduction()
    {
        var reproducibleOrganisms = organisms
            .Where(o => o is IReproducible && o.IsAlive && ((IReproducible)o).CanReproduce())
            .ToList();

        foreach (var organism in reproducibleOrganisms)
        {
            if (random.NextDouble() > 0.5)
            {
                ((IReproducible)organism).Reproduce();

                var newOrganism = CreateOffspring(organism);
                if (newOrganism != null)
                {
                    organisms.Add(newOrganism);
                }
            }
        }
    }

    private LivingOrganism CreateOffspring(LivingOrganism parent)
    {
        return parent switch
        {
            Animal animal => new Animal(10.0, 0, 0.5, animal.Species, animal.Speed * 0.9, animal.DietType),
            Plant plant => new Plant(8.0, 0, 0.2, plant.Species, plant.GrowthRate, plant.IsFlowering),
            Microorganism micro => new Microorganism(5.0, 0, 0.1, micro.Species, micro.ReproductionRate, micro.Habitat),
            _ => null
        };
    }

    private void PrintStatistics()
    {
        Console.WriteLine($"\nСтатистика екосистеми:");
        Console.WriteLine($"Загальна кількість організмів: {organisms.Count}");
        Console.WriteLine($"Тварини: {organisms.OfType<Animal>().Count()}");
        Console.WriteLine($"Рослини: {organisms.OfType<Plant>().Count()}");
        Console.WriteLine($"Мікроорганізми: {organisms.OfType<Microorganism>().Count()}");
        Console.WriteLine($"Живі організми: {organisms.Count(o => o.IsAlive)}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("Симуляція екосистеми");

            Ecosystem ecosystem = new Ecosystem();

            ecosystem.AddOrganism(new Animal(20.0, 2, 3.0, "Вовк", 8.0, "carnivore"));
            ecosystem.AddOrganism(new Animal(15.0, 1, 1.5, "Заєць", 5.0, "herbivore"));
            ecosystem.AddOrganism(new Animal(18.0, 3, 2.0, "Ведмідь", 6.0, "omnivore"));

            ecosystem.AddOrganism(new Plant(12.0, 2, 1.0, "Дуб", 0.3, true));
            ecosystem.AddOrganism(new Plant(8.0, 1, 0.5, "Трава", 0.1, false));
            ecosystem.AddOrganism(new Plant(10.0, 3, 0.8, "Ялина", 0.2, false));

            ecosystem.AddOrganism(new Microorganism(6.0, 1, 0.01, "Бактерія", 2.0, "вода"));
            ecosystem.AddOrganism(new Microorganism(5.0, 2, 0.02, "Вірус", 3.0, "повітря"));

            for (int day = 1; day <= 5; day++)
            {
                Console.WriteLine($"\nДень {day}:");
                ecosystem.SimulateDay();

                if (day < 5)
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
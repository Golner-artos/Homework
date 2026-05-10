using System;
using System.Collections.Generic;
using System.Linq;

namespace Homework;

class Program
{
    static void Main(string[] args)
    {
        Conveyor conveyor = new Conveyor(5);
        Loader loader = new Loader();
        IMechanic mechanic = new MechanicHandler();
        conveyor.MaterialsEnded += () =>{loader.LoadMaterials(conveyor);};
        conveyor.ConveyorBroken += () =>{mechanic.ShowRepairInfo();mechanic.Repair();};
        conveyor.Start();
        Console.ReadKey();
    }
}
interface IMechanic
{
    void Repair();
    void ShowRepairInfo();
}
class MechanicHandler : IMechanic
{
    public void Repair()
    {
        Console.WriteLine("Mechanic is repairing the conveyor");
        Thread.Sleep(2000);

        Console.WriteLine("Repair completed!");
    }
    public void ShowRepairInfo()
    {
        Console.WriteLine("Notification: Conveyor is broken.");
    }
}
class Loader
{
    public void LoadMaterials(Conveyor conveyor)
    {
        Console.WriteLine("Loader is supplying a new batch of materials...");
        Thread.Sleep(1500);
        conveyor.Materials += 10;
        Console.WriteLine($"Materials refilled. Current amount: {conveyor.Materials}");
    }
}
class Conveyor
{
    public int Materials { get; set; }

    private Random random = new Random();
    public event Action MaterialsEnded;
    public event Action ConveyorBroken;
    public Conveyor(int materials)
    {
        Materials = materials;
    }
    public void Start()
    {
        Console.WriteLine("Conveyor started");

        for (int i = 1; i <= 20; i++)
        {
            Thread.Sleep(1000);
            if (Materials <= 0)
            {
                Console.WriteLine("Materials have run out");
                MaterialsEnded?.Invoke();
            }
            int chance = random.Next(1, 11);
            if (chance == 3)
            {
                Console.WriteLine("\nConveyor has broken down!");
                ConveyorBroken?.Invoke();
            }
            if (Materials > 0)
            {
                Materials--;
                Console.WriteLine($"Part #{i} produced. Remaining materials: {Materials}");
            }
        }
        Console.WriteLine("Conveyor operation finished.");
    }
}

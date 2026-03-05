using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GuF.Models;
using GuF.Services;

namespace GuF
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("||ЭТАП 1: Паттерн Builder||\n");

            Computer computer = new ComputerBuilder()
                .WithCPU("Intel Core i5 13600KF")
                .WithGPU("NVIDIA RTX 3090")
                .WithRAM(32)
                .WithComponent("Gigabyte B760m")
                .WithComponent("Samsung EVO990 Pro")
                .Build();
            computer.Display();

            Console.WriteLine("||Фабричный метод||\n");

            Computer officePC = new OfficeComputerFactory().Construct();
            Console.WriteLine("Офисный ПК:");
            officePC.Display();

            Computer gamingPC = new GamingComputerFactory().Construct();
            Console.WriteLine("Игровой ПК:");
            gamingPC.Display();

            Console.WriteLine("||ЭТАП 2: Паттерн Prototype||\n");

            Computer original = new ComputerBuilder()
                .WithCPU("Intel Core i7-12700K")
                .WithRAM(32)
                .WithGPU("RTX 4070")
                .WithComponent("SSD 1TB")
                .Build();

            Console.WriteLine("Оригинал:");
            original.Display();

            Computer shallowCopy = original.ShallowCopy();
            shallowCopy.AdditionalComponents.Add("NEW_COMPONENT_SHALLOW");

            Console.WriteLine("После изменения ShallowCopy:");
            Console.WriteLine($"Оригинал: {string.Join(", ", original.AdditionalComponents)}");
            Console.WriteLine($"Клон: {string.Join(", ", shallowCopy.AdditionalComponents)}");
            Console.WriteLine($"ReferenceEquals: {ReferenceEquals(original.AdditionalComponents, shallowCopy.AdditionalComponents)}\n");

            Computer original2 = new ComputerBuilder()
                .WithCPU("Intel Core i9-9900K")
                .WithRAM(64)
                .WithGPU("RTX 3080")
                .WithComponent("SSD 1TB")
                .Build();

            Computer deepCopy = original2.DeepCopy();
            deepCopy.AdditionalComponents.Add("NEW_COMPONENT_DEEP");

            Console.WriteLine("После изменения DeepCopy:");
            Console.WriteLine($"Оригинал: {string.Join(", ", original2.AdditionalComponents)}");
            Console.WriteLine($"Клон: {string.Join(", ", deepCopy.AdditionalComponents)}");
            Console.WriteLine($"ReferenceEquals: {ReferenceEquals(original2.AdditionalComponents, deepCopy.AdditionalComponents)}\n");

            Console.WriteLine("||ЭТАП 3: Паттерн Singleton||\n");

            PrototypeRegistry registry1 = PrototypeRegistry.Instance;
            PrototypeRegistry registry2 = PrototypeRegistry.Instance;
            Console.WriteLine($"ReferenceEquals реестров: {ReferenceEquals(registry1, registry2)}");

            Computer gamingFromRegistry = registry1.GetPrototype("gaming");
            Console.WriteLine("\nПрототип из реестра:");
            gamingFromRegistry.Display();

            gamingFromRegistry.AdditionalComponents.Add("Custom Cooling");
            gamingFromRegistry.RAM = 64;

            Computer gamingFromRegistry2 = registry1.GetPrototype("gaming");
            Console.WriteLine("Повторное получение прототипа:");
            gamingFromRegistry2.Display();

            Console.WriteLine("||Проверка потокобезопасности ||\n");

            Task[] tasks = new Task[10];
            PrototypeRegistry[] instances = new PrototypeRegistry[10];

            for (int i = 0; i < 10; i++)
            {
                int index = i;
                tasks[i] = Task.Run(() =>
                {
                    instances[index] = PrototypeRegistry.Instance;
                });
            }

            Task.WaitAll(tasks);

            bool allSame = true;
            for (int i = 1; i < 10; i++)
            {
                if (!ReferenceEquals(instances[0], instances[i]))
                {
                    allSame = false;
                    break;
                }
            }
            Console.WriteLine($"Все потоки получили один экземпляр: {allSame}");
        }
    }
}
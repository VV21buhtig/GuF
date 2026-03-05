# GuF - Документация по проекту

## Содержание
1. [GuF.csproj](#gufcsproj)
2. [Program.cs](#programcs)
3. [Models](#models)
   1. [Computer.cs](#computercs)
4. [Services](#services)
   1. [ComputerBuilder.cs](#computerbuildercs)
   2. [GamingComputerFactory.cs](#gamingcomputerfactorycs)
   3. [HomeComputerFactory.cs](#homecomputerfactorycs)
   4. [IComputerFactory.cs](#icomputerfactorycs)
   5. [OfficeComputerFactory.cs](#officecomputerfactorycs)
   6. [PrototypeRegistry.cs](#prototyperegistrycs)

## FILE 1: GuF.csproj

<a id='gufcsproj'></a>

```xml
﻿<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
```

---

## FILE 2: Computer.cs

<a id='computercs'></a>

```csharp
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GuF.Models
{
    public class Computer
    {
        public string CPU;
        public int RAM;
        public string GPU;
        public List<string> AdditionalComponents;

        public Computer(string cpu, int ram, string gpu, List<string> additionalComponents)
        {
            CPU = cpu;
            RAM = ram;
            GPU = gpu;
            AdditionalComponents = additionalComponents;
        }

        public void Display()
        {
            Console.WriteLine("||Конфигурация компьютера||");
            Console.WriteLine($"Процессор: {CPU}");
            Console.WriteLine($"Оперативная память: {RAM} ГБ");
            Console.WriteLine($"Видеокарта: {GPU}");
            Console.WriteLine("Дополнительные компоненты:");
            foreach (var comp in AdditionalComponents)
            {
                Console.WriteLine($"  - {comp}");
            }
            Console.WriteLine();
        }

        public Computer ShallowCopy()
        {
            return (Computer)this.MemberwiseClone();
        }

        public Computer DeepCopy()
        {
            return new Computer(CPU, RAM, GPU, new List<string>(AdditionalComponents));
        }
    }
}
```

---

## FILE 3: Program.cs

<a id='programcs'></a>

```csharp
﻿using System;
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
```

---

## FILE 4: ComputerBuilder.cs

<a id='computerbuildercs'></a>

```csharp
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GuF.Models;

namespace GuF.Services
{
    public class ComputerBuilder
    {
        private string _cpu;
        private int _ram;
        private string _gpu;
        private List<string> _additionalComponents = new();

        public ComputerBuilder WithCPU(string cpu)
        {
            _cpu = cpu;
            return this;
        }

        public ComputerBuilder WithRAM(int ram)
        {
            _ram = ram;
            return this;
        }

        public ComputerBuilder WithGPU(string gpu)
        {
            _gpu = gpu;
            return this;
        }

        public ComputerBuilder WithComponent(string component)
        {
            _additionalComponents.Add(component);
            return this;
        }

        public Computer Build()
        {
            return new Computer(_cpu, _ram, _gpu, _additionalComponents);
        }
    }
}
```

---

## FILE 5: GamingComputerFactory.cs

<a id='gamingcomputerfactorycs'></a>

```csharp
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GuF.Models;
using GuF.Services;

namespace GuF.Services
{ 
    public class GamingComputerFactory : IComputerFactory
    {
        public Computer Construct()
        {
            return new ComputerBuilder()
                .WithCPU("AMD Ryzen 9 7950X3D")
                .WithRAM(64)
                .WithGPU("NVIDIA GeForce RTX 4090")
                .WithComponent("SSD 1TB NVMe")
                .WithComponent("HDD 2TB")
                .WithComponent("RGB Cooling")
                .Build();
        }
    }
}
```

---

## FILE 6: HomeComputerFactory.cs

<a id='homecomputerfactorycs'></a>

```csharp
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GuF.Models;
using GuF.Services;

namespace GuF.Services
{
    public class HomeComputerFactory : IComputerFactory
    {
        public Computer Construct()
        {
            return new ComputerBuilder()
                .WithCPU("Intel Core i9-14600K")
                .WithRAM(32)
                .WithGPU("NVIDIA GeForce RTX 2080")
                .WithComponent("SSD 512GB")
                .WithComponent("DVD Drive")
                .Build();
        }
    }
}
```

---

## FILE 7: IComputerFactory.cs

<a id='icomputerfactorycs'></a>

```csharp
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GuF.Models;

namespace GuF.Services
{
    public interface IComputerFactory
    {
        Computer Construct();
    }
}
```

---

## FILE 8: OfficeComputerFactory.cs

<a id='officecomputerfactorycs'></a>

```csharp
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GuF.Models;
using GuF.Services;

namespace GuF.Services
{
    public class OfficeComputerFactory : IComputerFactory
    {
        public Computer Construct()
        {
            return new ComputerBuilder()
                .WithCPU("Intel Core i5-9400F")
                .WithRAM(16)
                .WithGPU("Intel UHD Graphics 730")
                .WithComponent("SSD 512GB")
                .WithComponent("Keyboard")
                .WithComponent("Mouse")
                .Build();
        }
    }
}
```

---

## FILE 9: PrototypeRegistry.cs

<a id='prototyperegistrycs'></a>

```csharp
﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GuF.Models;
using GuF.Services;

namespace GuF.Services
{ 
    public sealed class PrototypeRegistry
    {
        private static readonly Lazy<PrototypeRegistry> _instance =
            new Lazy<PrototypeRegistry>(() => new PrototypeRegistry());

        private readonly Dictionary<string, Computer> _prototypes;

        private PrototypeRegistry()
        {
            _prototypes = new Dictionary<string, Computer>();
            _prototypes["office"] = new OfficeComputerFactory().Construct();
            _prototypes["gaming"] = new GamingComputerFactory().Construct();
            _prototypes["home"] = new HomeComputerFactory().Construct();
        }

        public static PrototypeRegistry Instance => _instance.Value;

        public Computer GetPrototype(string key)
        {
            if (!_prototypes.ContainsKey(key))
            {
                throw new KeyNotFoundException($"Прототип '{key}' не найден");
            }
            return _prototypes[key].DeepCopy();
        }
    }
}
```

---


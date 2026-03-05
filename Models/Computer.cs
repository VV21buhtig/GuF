using System;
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
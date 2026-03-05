using System;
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
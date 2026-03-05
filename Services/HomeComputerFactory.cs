using System;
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
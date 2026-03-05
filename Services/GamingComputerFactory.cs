using System;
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
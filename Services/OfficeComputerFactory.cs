using System;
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
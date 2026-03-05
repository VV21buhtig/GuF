using System;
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
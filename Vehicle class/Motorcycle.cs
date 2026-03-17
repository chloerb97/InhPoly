using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehicle_class
{
    internal class Motorcycle : Vehicle
    {
        public bool HasSidecar;
        public Motorcycle(string make, string model, bool hasSidecar, Engine engineType) : base(make, model, engineType)
        {
            EngineType = new MotorcycleEngine(150, FuelType.Unleaded);
            HasSidecar = hasSidecar;
        }
    }
}


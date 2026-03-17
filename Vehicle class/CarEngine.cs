using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehicle_class
{
    public class CarEngine : Engine
    {
        public CarEngine(int horsepower, FuelType fuelType) : base(horsepower, fuelType)
        {
            Horsepower = 50;
            FuelType = FuelType.Leaded;
        }
    }
}

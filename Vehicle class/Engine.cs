using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vehicle_class
{
    public abstract class Engine
    {
        public bool Running;
        public int Horsepower;
        public FuelType FuelType;
        public Engine(int horsepower, FuelType fuelType)
        {
            Horsepower = horsepower;
            FuelType = fuelType;

        }
    }
   
        
}

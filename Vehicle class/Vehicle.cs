namespace Vehicle_class
{
    public abstract class Vehicle
    {
        public string Make {  get; set; }
        public string Model { get; set; }
        public int Speed { get; set; }
        public Engine EngineType;
        public Vehicle(string make, string model, Engine engineType)
        {
            Make = make;
            Model = model;
            EngineType = engineType;
        }
    }
}

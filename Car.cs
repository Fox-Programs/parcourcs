namespace CSharpDiscovery.Quest04
{
    public class Car : Vehicule
    {
        public string Model { get; set; }
        public Car() : base()
        {
            Brand = "Unknown";
        }

        public Car(string Model, string brand, string color, int currentSpeed = 0) : base(brand, color, currentSpeed) {this.Model = Model;}
        public override string ToString()
        {
            return $"{Color} {Brand} {Model}";
        }
    }
}
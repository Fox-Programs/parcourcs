namespace CSharpDiscovery.Quest04
{
    interface IThermalCar
    {
        int FuelLevel { get; set; }
        void FillUp();
        int GetFuelLevel();
    }

    interface IElectricCar
    {
        int BatteryLevel { get; set; }
        void Recharge();
        int GetBatteryLevel();
    }
}
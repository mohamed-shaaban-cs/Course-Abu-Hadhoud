using System;

public class Program
{

    public class TemperatureChangedEventArgs : EventArgs
    {
        public double NewTemperature { get; }
        public double OldTemperature { get; }
        public double Difference { get; }

        public TemperatureChangedEventArgs(double newTemperature, double oldTemperature)
        {
            NewTemperature = newTemperature;
            OldTemperature = oldTemperature;
            Difference = newTemperature - oldTemperature;
             if(Difference < 0)
                Difference = -Difference;
        }
    }

    public class Thermostat
    {
        public event EventHandler<TemperatureChangedEventArgs> TemperatureChanged;
        void RaiseTemperatureChanged(double newTemperature, double oldTemperature)
        {
            TemperatureChanged?.Invoke(this, new TemperatureChangedEventArgs(newTemperature, oldTemperature));
        }

        private double OldTemperature;
        private double currentTemperature;

        public void SetTemperature(double newTemperature)
        {
            if (newTemperature != currentTemperature)
            {
                double oldTemperature = currentTemperature;
                currentTemperature = newTemperature;
                RaiseTemperatureChanged(newTemperature, oldTemperature);
            }
        }

    }

    public class TemperatureDisplay
    {
        public void subscribe(Thermostat thermostat)
        {
            thermostat.TemperatureChanged += Thermostat_TemperatureChanged;
        }

        private void Thermostat_TemperatureChanged(object sender, TemperatureChangedEventArgs e)
        {
            
            Console.WriteLine($"Temperature changed from {e.OldTemperature} to {e.NewTemperature}. Difference: {e.Difference}C");
        }
    }

    static void Main()
    {
        Thermostat thermostat = new Thermostat();
        TemperatureDisplay display = new TemperatureDisplay();

        display.subscribe(thermostat);

        thermostat.SetTemperature(20);
        thermostat.SetTemperature(20);
        thermostat.SetTemperature(15);
        thermostat.SetTemperature(28);
        thermostat.SetTemperature(28);
        thermostat.SetTemperature(35);
        thermostat.SetTemperature(35);
        thermostat.SetTemperature(35);

    }
}

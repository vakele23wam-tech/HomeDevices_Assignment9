using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment9
{
    internal class Thermostat : NonSwitchableDevice
    {
        public double TargetTemperature { get; set; }
        public double CurrentTemperature { get; set; }

        public Thermostat(string name, double currentTemp, double targetTemp) : base(name)
        {
            CurrentTemperature = currentTemp;
            TargetTemperature = targetTemp;
        }

        public override int RatedWatts => 300;

        public void SetTargetTemperature(double temperature)
        {
            TargetTemperature = temperature;
        }

        public override string Report()
        {
            string status = CurrentTemperature < TargetTemperature ? "Heating" : "Cooling";
            return $"{Name} | {status}\n | target {TargetTemperature}C, now {CurrentTemperature}C";
        }
    }
}
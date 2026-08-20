using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment9
{
    internal abstract class SwitchableDevice : Device
    {
        public bool IsOn { get; set; }
        public abstract int RatedWatts { get; }

        protected SwitchableDevice(string name) : base(name)
        {
            IsOn = false;
            Status = "Off";
        }

        public void TurnOn()
        {
            IsOn = true;
            Status = "On";
            TotalKilowattHours += RatedWatts / 1000.0;
        }

        public void TurnOff()
        {
            IsOn = false;
            Status = "Off";
        }

        public void Toggle()
        {
            if (IsOn)
            {
                TurnOff();
            }
            else
            {
                TurnOn();
            }
        }

        public override void RecordHour()
        {
            if (IsOn)
            {
                TotalKilowattHours += RatedWatts / 1000.0;
            }
        }

        public override string Report()
        {
            return $"{Name} | {Status} | {RatedWatts}W | {TotalKilowattHours:F3} kWh";
        }
    }
}

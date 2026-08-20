using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment9
{
    internal abstract class NonSwitchableDevice : Device
    {
        public bool IsOn { get; } = true;
        public abstract int RatedWatts { get; }

        protected NonSwitchableDevice(string name) : base(name)
        {
            Status = "Always On";
        }

        public override void RecordHour()
        {
            TotalKilowattHours += RatedWatts / 1000.0;
        }

        public override string Report()
        {
            return $"{Name} is Always On, Status: {Status}, Total Kilowatt Hours: {TotalKilowattHours}";
        }
    }
}

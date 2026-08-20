using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment9
{
    internal class SecurityCamera : SwitchableDevice
    {
        public int Recordings { get; set; }

        public SecurityCamera(string name) : base(name)
        {
            Recordings = 0;
        }

        public override int RatedWatts => 12;

        public override string Report()
        {
            string baseReport = $"{Name} | {Status} | {RatedWatts}W | {TotalKilowattHours:F3} kWh";
            return $"{baseReport}\n | {Recordings} recordings";
        }
    }
}

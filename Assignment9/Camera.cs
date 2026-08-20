using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using System.Xml.Linq;

namespace Assignment9
{
    internal class Camera : SwitchableDevice
    {
        public Camera(string name) : base(name)
        {
        }

        public override int RatedWatts => 12;

        public override string Report()
        {
            return $"{Name} is {(IsOn ? "On" : "Off")}, Status: {Status}, Total Kilowatt Hours: {TotalKilowattHours}";
        }
    }
}

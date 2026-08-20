using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment9
{
    internal class DoorSensor : NonSwitchableDevice
    {
        public int DoorOpenings { get; set; }
        public bool IsDoorOpen { get; set; }

        public DoorSensor(string name) : base(name)
        {
            DoorOpenings = 0;
            IsDoorOpen = false;
        }

        public override int RatedWatts => 10;

        public void RecordDoorOpening()
        {
            IsDoorOpen = true;
            DoorOpenings++;
        }

        public void CloseDoor()
        {
            IsDoorOpen = false;
        }

        public override string Report()
        {
            string doorStatus = IsDoorOpen ? "Open" : "Closed";
            return $"{Name} | {doorStatus}\n | opened {DoorOpenings} times today";
        }
    }
}

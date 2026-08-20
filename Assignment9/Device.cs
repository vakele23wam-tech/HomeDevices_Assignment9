using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment9
{
    internal abstract class Device
    {
        public string Name { get; }
        public string Status { get; protected set; }
        public double TotalKilowattHours { get; set; }

        protected Device(string name)
        {
            Name = name;
            Status = "Initialized";
            TotalKilowattHours = 0;
        }

        public virtual void RecordHour()
        {
            // Base implementation does nothing
            // Subclasses override this to track energy consumption
        }

        public abstract string Report();  
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment9
{
    internal class Kettle : SwitchableDevice
    {
        public Kettle(string name) : base(name)
        {
        }

        public override int RatedWatts => 2200;
    }
}
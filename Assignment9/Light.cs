using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment9
{
    internal class Light : SwitchableDevice
    {
        public Light(string name) : base(name)
        {
        }

        public override int RatedWatts => 9;
    }
}

using System;
using System.Collections.Generic;

namespace Assignment9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Create a list containing at least one of each device
            List<Device> devices = new List<Device>
            {
                new Light("Kitchen Light"),
                new Kettle("Kettle"),
                new SecurityCamera("Front Camera"),
                new Thermostat("Thermostat", 19.5, 21.0),
                new DoorSensor("Front Door")
            };

            // 2. Turn on select switchable devices (Light & Security Camera)
            if (devices[0] is SwitchableDevice light)
            {
                light.TurnOn();
            }

            if (devices[2] is SwitchableDevice camera)
            {
                camera.TurnOn();
                if (camera is SecurityCamera secCamera)
                {
                    secCamera.Recordings = 4;
                }
            }

            // (Optional) Simulate some door events
            if (devices[4] is DoorSensor frontDoor)
            {
                for (int i = 0; i < 6; i++)
                {
                    frontDoor.RecordDoorOpening();
                    frontDoor.CloseDoor();
                }
            }

            // 3. Simulate a 24-hour day passing
            for (int hour = 0; hour < 24; hour++)
            {
                foreach (var device in devices)
                {
                    device.RecordHour(); // Calls the virtual method for every device
                }
            }

            // 4. Print individual reports and calculate total house energy
            double houseTotalEnergy = 0.0;

            foreach (var device in devices)
            {
                Console.WriteLine(device.Report());
                houseTotalEnergy += device.TotalKilowattHours;
            }

            // 5. Output overall house energy total
            Console.WriteLine("---");
            Console.WriteLine($"House total: {houseTotalEnergy:F3} kWh");
        }
    }
}

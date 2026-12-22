using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_05.Classes
{
    internal static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            Console.WriteLine(shipment.PrintShipmentInfo());
            Console.WriteLine($"{shipment.GetType().Name} Printed Successfully.");
            Console.WriteLine("------------------------------------------");

        }
    }
}

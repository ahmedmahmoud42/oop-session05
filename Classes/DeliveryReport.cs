using OOP_05.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_05.Classes
{
    internal static class DeliveryReport
    {
        public static string PrintShipment(ITrackable shipment)
        {
            return shipment.GetTrackingStatus();
        }
        public static decimal PrintInsurance(IInsurable shipment)
        {
            return shipment.CalculateEnsurance();
        }
    }
}

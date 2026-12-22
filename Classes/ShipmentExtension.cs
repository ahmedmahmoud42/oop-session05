using OOP_05.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace OOP_05.Classes
{
    internal static class ShipmentExtension
    {
        public static string GetSummary(this Shipment shipment)
        {
            string trackingStatus = ((ITrackable)shipment).GetTrackingStatus();
            return $"{shipment.TrackingCode} | {shipment.GetType().Name} | {shipment.Weight} | {trackingStatus}";
        }
        public static  bool IsDelivered(this Shipment shipment)
        {
            string trackingStatus = ((ITrackable)shipment).GetTrackingStatus();
            if (trackingStatus == "Has Been Delivered.")
                return true ;
            else return false ;
        }
  
    }
}

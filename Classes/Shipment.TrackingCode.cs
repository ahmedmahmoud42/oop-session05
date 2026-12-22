using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_05.Classes
{
    internal partial class Shipment
    {
        #region Methods
        public bool UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = (double)newFee;
                return true;
            }
            return false;
        }
        public bool UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                Weight = (double)newWeight;
                return true;
            }
            return false;
        }
        public bool UpdateWeight(decimal newWeight, decimal extraWeight)
        {
            if (newWeight > 0 && extraWeight > 0)
            {
                Weight = (double)newWeight + (double)extraWeight;
                return true;
            }
            return false;
        }

        public abstract string PrintShipmentInfo();
        public abstract Shipment CopyShipment();
        public abstract Shipment ShallowCopy();
        public abstract Shipment DeepCopy();

        public static int GetTotalShipmentsCreated() => TotalShipmentsCreated;

        public abstract string GetTrackingStatus();

        public abstract decimal CalculateEnsurance();
        #endregion
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking Status Changed to : {newStatus}");
        }
    }
}

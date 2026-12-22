using OOP_05.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_05.Classes
{
    internal class StandardShipment : Shipment
    {
        #region Constructor
        public StandardShipment(string trackingCode, string description, double weight, double deliveryFee, DeliveryAddress? destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        public override double EstimatedCost => DeliveryFee + (Weight * 5);

        #endregion
        #region Interfaces Implementation
        public override string GetTrackingStatus()
        {
            return $"is Ready.";
        }
        public override decimal CalculateEnsurance()
        {
            return (decimal)EstimatedCost * 0.05m;
        }
        #endregion
        #region Method

        public override string PrintShipmentInfo()
        {
            return
            $"Tracking Code : {TrackingCode}\n" +
            $"Description : {Description}\n" +
            $"Weight : {Weight}\n" +
            $"Delivery Fee : {DeliveryFee}\n" +
            $"Estimated Cost : {EstimatedCost}\n" +
            $"Destination : {Destination.GetFullAddress()}";
        }

        public override Shipment CopyShipment()
        {
            return new StandardShipment(TrackingCode , Description , Weight , DeliveryFee  , Destination);
        }

        public override Shipment ShallowCopy()
        {
           return (Shipment)MemberwiseClone();
        }
        public override Shipment DeepCopy()
        {
            Shipment result = (Shipment)MemberwiseClone();
            result.Destination = new DeliveryAddress(Destination.City , Destination.Street , Destination.BuildingNumber);
            return result;
        }





        #endregion
    }
}

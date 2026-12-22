using OOP_05.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_05.Classes
{
    internal class ExpressShipment : Shipment
    {
        #region Attributes

        private double extraFee;

        #endregion
        #region Properties

        public double ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
            }
        }

        public override double EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;
        #endregion
        #region Constructors


        public ExpressShipment(string trackingCode, string description, double weight, double deliveryFee, DeliveryAddress? destination, double extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
        #endregion
        #region Interfaces Implementation
        public override string GetTrackingStatus()
        {
            return $"is Out For Delivery.";
        }
        public override decimal CalculateEnsurance()
        {
            return (decimal)EstimatedCost * 0.08m;
        }
        #endregion
        #region Methods

        public override string PrintShipmentInfo()
        {
            return 
            $"Tracking Code : {TrackingCode}\n" +
            $"Description : {Description}\n" +
            $"Weight : {Weight}\n" +
            $"Delivery Fee : {DeliveryFee}\n" +
            $"Estimated Cost : {EstimatedCost}\n" +
            $"Destination : {Destination.GetFullAddress()}\n" +
            $"Extrta Fee : {ExtraFee}";
        }
        public override Shipment CopyShipment()
        {
            return new ExpressShipment(TrackingCode, Description, Weight, DeliveryFee, Destination , ExtraFee);
        }
        public override Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }
        public override Shipment DeepCopy()
        {
            Shipment result = (Shipment)MemberwiseClone();
            result.Destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);
            return result;
        }

        #endregion
    }
}

using OOP_05.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_05.Classes
{
    internal class InternationalShipment : Shipment
    {

        #region Attributes
        private string destinationCountry;
        private double customesFee;



        #endregion
        #region Properties
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }
        public double CustomesFee
        {
            get { return customesFee; }
            set
            {
                if (value >= 0)
                    customesFee = value;
            }
        }


        public override double EstimatedCost => DeliveryFee + (Weight * 5) + CustomesFee;
        #endregion
        #region Constructors

        public InternationalShipment(string trackingCode, string description, double weight, double deliveryFee, DeliveryAddress? destination, double customesFee, string destinationCountry) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            CustomesFee = customesFee;
            DestinationCountry = destinationCountry;
        }

        #endregion
        #region Interfaces Implementations
        public override string GetTrackingStatus()
        {
            return "Has Been Delivered.";
        }
        public override decimal CalculateEnsurance()
        {
            return (decimal)EstimatedCost * 0.12m;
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
           $"Destination Country : {DestinationCountry}\n" +
           $"CustomesFee : {CustomesFee}";
        }
        public virtual void GenerateCustomReport()
        {
            Console.WriteLine($"Custom Report for Shipment {GetType().Name}");

        }
        public override Shipment CopyShipment()
        {
            return new InternationalShipment(TrackingCode, Description, Weight, DeliveryFee, Destination, CustomesFee , DestinationCountry);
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

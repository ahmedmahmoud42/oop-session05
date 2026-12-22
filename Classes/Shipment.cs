using OOP_05.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_05.Classes
{
    internal  abstract partial class Shipment : ITrackable , IInsurable
    {
        #region Attributes
        private string trackingCode;
        private string description;
        private double weight;
        private double deliveryFee;
        public  static int TotalShipmentsCreated; // 4
        #endregion
        #region Properties
        public string TrackingStatus { get; set; }
        public string TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }
        public double Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }
        public double DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }
        public abstract double EstimatedCost { get; }

        #endregion
        #region Constructors
        static Shipment() // 5
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }


        public Shipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Tracking code cannot be null or whitespace");

            TrackingCode = trackingCode;
            Description = "Unknown";
            weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("", "", 0);
        }
        public Shipment() : this("Unkown")
        {

        }
        public Shipment(string trackingCode, string description, double weight, double deliveryFee, DeliveryAddress? destination) : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination ?? new DeliveryAddress("", "", 0);
            TotalShipmentsCreated++;
        }

        #endregion
        partial void OnTrackingStatusChanged(string newStatus);
        public void TrackingStatusCahnge(string newStatus)
        {
            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        } 
    }
}

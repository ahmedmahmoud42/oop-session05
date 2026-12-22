using OOP_05.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_05.Classes
{
    internal class DeliveryCenter
    {
        #region Attributes
        private int capacity = 20;
        private Shipment[] shipments;
        private Driver[] drivers;
        #endregion
        #region Properties
        public string CenterName { get; set; }
        public Driver DriverInfo { get; set; }

        #endregion
        #region Constructors
        public DeliveryCenter()
        {
            shipments = new Shipment[capacity];
            drivers = new Driver[capacity];
        }
        #endregion
        #region Methods

        public void PrintTrackingStatus()
        {


            foreach (ITrackable ship in shipments)
            {
                if (shipments is not null && ship is not null)
                {
                    Console.WriteLine(ship.GetTrackingStatus());
                    Console.WriteLine("----------------------------");
                    Console.WriteLine();
                }
            }
            #region Other Ways
            //for (int i = 0; i < shipments!.Length; i++)
            //{
            //    if ( shipments is not null && shipments[i] is not null && /*Pattern Matching*/shipments[i] is ITrackable trackable)
            //        Console.WriteLine(trackable.GetTrackingStatus());
            //}

            //for (int i = 0; i < shipments!.Length; i++)
            //{
            //    if (shipments is not null && shipments[i] is not null )
            //        Console.WriteLine(((ITrackable)shipments[i]).GetTrackingStatus());
            //} 
            #endregion
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipments is null || shipment is null)
                return false;

            for (int i = 0; i < capacity; i++)
            {
                if (shipments[i] == shipment)
                    return false;
                if (shipments[i] is null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }
        public bool AddDriver(Driver driver)
        {
            if (drivers is null || driver is null)
                return false;

            for (int i = 0; i < capacity; i++)
            {
                if (drivers[i] is not null && drivers[i].DriverId == driver.DriverId)
                    return false;
                if (drivers[i] is null)
                {
                    drivers[i] = driver;
                    return true;
                }
            }
            return false;
        }


        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode) || shipments is null)
                return false;

            for (int i = 0; i < capacity; i++)
            {
                if (shipments[i] is not null && shipments[i].TrackingCode.ToLower() == trackingCode.ToLower())
                {
                    shipments[i] = null!;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            if (shipments is not null && shipments.Length > 0)
            {
                foreach (Shipment shipment in shipments)
                {
                    if (shipment is null)
                        continue;
                    Console.WriteLine(shipment.PrintShipmentInfo());
                    Console.WriteLine("------------------");
                }
            }
        }
        #endregion
    }
}

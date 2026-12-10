using C50_GSatTue_OOP02.Structs;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02.Classes
{
    internal class Shipment
    {
       
        #region Fields

        private string trackingCode="Unknown";
        private string description="Unknown";
        private decimal weight;
        private decimal deliveryFee;

        #endregion

        #region Properties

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

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }
        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost
        {
            get => DeliveryFee + (Weight * 5);
        }


        #endregion

        #region Constructor


        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50m;
            Destination = new DeliveryAddress("Default", "Default Street", 0);
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        #endregion

        #region Methods

        public decimal UpdateDeliveryFee(decimal newFee)
        {
            return this.DeliveryFee = newFee;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine("===== Shipment Information =====");

            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");

            Console.WriteLine("================================");
        }

        #endregion


    }
}


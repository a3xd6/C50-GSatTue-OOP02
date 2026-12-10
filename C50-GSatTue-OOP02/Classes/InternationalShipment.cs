using C50_GSatTue_OOP02.Structs;
using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02.Classes
{
    internal class InternationalShipment : Shipment
    {


        #region Constructors

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, decimal customsFee, string destinationCountry, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            CustomsFee = customsFee;
			DestinationCountry = destinationCountry;
        }

        #endregion

        #region Properties

        private string destinationCountry="Unknown";

		public string DestinationCountry
        {
			get { return destinationCountry; }
			set 
			{
				if (!string.IsNullOrWhiteSpace(value))
					destinationCountry = value;
			}
		}

		private decimal customsFee;

		public decimal CustomsFee
        {
			get { return customsFee; }
			set 
			{
				if (value >= 0)
					customsFee = value;
			}
		}

        public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;

        #endregion

        #region Methods

        public override void PrintShipment()
        {
            Console.WriteLine("===== International Shipment =====");

            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination Country: {destinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");

            Console.WriteLine("================================");
        }

        #endregion

    }
}

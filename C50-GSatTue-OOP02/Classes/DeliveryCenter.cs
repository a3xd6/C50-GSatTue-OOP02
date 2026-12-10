using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP02.Classes
{
    internal class DeliveryCenter
    {

        #region Fields

        private Shipment[] shipments;
        private int full;

        #endregion

        #region Constructors

        public DeliveryCenter()
        {
            shipments = new Shipment[20];
            full = 0;
            CenterName = string.Empty;
        }

        #endregion

        #region Properties
        public string CenterName { get; set; }

        #endregion

        #region indexers

        public Shipment this[int position]
        {
            get
            {

                if (position >= 0 && position < shipments.Length)
                    return shipments[position];
                else
                    return default!;

            }
            set
            {
                if (position >= 0 && position < shipments.Length)
                    shipments[position] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < full; i++)
                    if (string.Equals(shipments[i].TrackingCode, trackingCode, StringComparison.OrdinalIgnoreCase))
                        return shipments[i];
                return default!;

            }

        }

        #endregion

        #region Methods

        public bool AddShipment(Shipment shipment)
        {
            if (full < 20)
            {
                shipments[full] = shipment;
                full++;
                return true;
            }
            return false;

        }


        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < full; i++)
            {
                if (String.Equals(shipments[i].TrackingCode, trackingCode, StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = i; j < full - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[full - 1] = null!;
                    full--;

                    return true;
                }
            }
            return false;
        }


        public void PrintAllShipments()
        {
            for (int i = 0; i < full; i++)
            {
                shipments[i].PrintShipment();
            }
        }

        #endregion
    }
}

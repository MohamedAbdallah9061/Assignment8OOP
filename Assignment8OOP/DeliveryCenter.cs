using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment8OOP
{
    public class DeliveryCenter
    {
        private Shipment[] shipments;
        private int shipmentCount;
        private string centerName;

        private Driver driver { get; set; }

        public Driver Driver
        {
            get { return driver; }
            set
            {
                if (value != null)
                    driver = value;
            }
        }
        public string CenterName
        {
            get { return centerName; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    centerName = value;
            }
        }


        public int ShipmentCount
        {
            get { return shipmentCount; }
        }
        public DeliveryCenter(int size)
        {
            if (size > 0 && size <= 20)
            {
                this.shipmentCount = size;
                this.shipments = new Shipment?[this.shipmentCount];

            }
            else
            {
                throw new ArgumentException("Size must be between 1 and 20.");
            }


        }

        public DeliveryCenter()
        {


            this.shipmentCount = 20;
            this.shipments = new Shipment?[this.shipmentCount];




        }
        public Shipment? this[string trackingCode]
        {
            get
            {
                if (shipments != null)
                {
                    foreach (var shipment in shipments)
                    {
                        if (shipment != null && shipment.TrackingCode == trackingCode)
                        {
                            return shipment;
                        }
                    }
                }
                return default;
            }
        }
        public Shipment? this[int postion]
        {
            get
            {
                if (shipments != null && postion >= 0 && postion < shipments.Length)
                {
                    return shipments[postion];
                }
                return default;


            }
            set
            {
                if (shipments != null && postion >= 0 && postion < shipments.Length)
                {
                    shipments[postion] = value;
                    return;
                }
                return;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipmentCount; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false; // No empty slot found
        }
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipmentCount; i++)
            {
                if (shipments[i] != null && shipments[i]!.TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false; // Shipment with the given tracking code not found
        }
        public void PrintAllShipments()
        {
            foreach (var shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.printShipmentDetails();
                }
            }
            
        }
    }
}

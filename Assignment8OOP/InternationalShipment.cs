using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment8OOP
{
    public class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customFee;
        public string DestinationCountry
        {
            get
            {

                return destinationCountry;
            }
            set
            {
                if (string.IsNullOrEmpty(destinationCountry))
                {
                    destinationCountry = value;
                }

            }
        }

        public decimal CustomFee
        {
            get
            {

                return customFee;

            }
            set
            {
                if (customFee >= 0)
                    customFee = value;
            }
        }
        public InternationalShipment() : base()
        {
            this.customFee = 0;
            this.destinationCountry = "Unknown";
        }
        public InternationalShipment(string trackingCode, string destinationCountry) : base(trackingCode)
        {
            this.destinationCountry = destinationCountry;
        }
        public InternationalShipment(string trackingCode, string description, double weight, double deliveryFee, DelliveryAddress address, string destinationCountry, decimal customFee)
            : base(trackingCode, description, weight, deliveryFee, address)
        {
            this.destinationCountry = destinationCountry;
            this.customFee = customFee;
        }
        public override double EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + (double)customFee; }
        }
        public override void printShipmentDetails()
        {
            base.printShipmentDetails();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Custom Fee: {CustomFee}");
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Generating customs report for shipment {TrackingCode} to {DestinationCountry} with custom fee {CustomFee}");
        }

    }
}

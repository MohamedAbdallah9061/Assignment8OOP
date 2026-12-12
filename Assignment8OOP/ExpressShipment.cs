using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment8OOP
{
    public class ExpressShipment : Shipment
    {
        private decimal extraFee;
        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                {
                    extraFee = value;
                }
            }
        }

        public override double EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + (double)ExtraFee; }
        }

        public ExpressShipment() : base()
        {
            this.ExtraFee = 0;

        }
        public ExpressShipment(string trackingCode, decimal extraFee) : base(trackingCode)
        {
            this.extraFee = extraFee;
        }
        public ExpressShipment(decimal extraFee, string trackingCode, string description, double weight, double deliveryFee, DelliveryAddress address)
            : base(trackingCode, description, weight, deliveryFee, address)
        {
            this.extraFee = extraFee;
        }
        public override void printShipmentDetails()
        {
            base.printShipmentDetails();
            Console.WriteLine($"Extra Fee: {ExtraFee}");
        }
    }
}

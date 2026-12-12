using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment8OOP
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        private int priorityLevel;
        public int PriorityLevel
        {
            get { return priorityLevel; }
            set
            {
                if (value >= 1 && value <= 5)
                    priorityLevel = value;
            }
        }
        public PriorityInternationalShipment() : base()
        {
            this.priorityLevel = 1;
        }
        public PriorityInternationalShipment(string trackingCode, string destinationCountry, int priorityLevel)
            : base(trackingCode, destinationCountry)
        {
            this.priorityLevel = priorityLevel;
        }
        public PriorityInternationalShipment(string trackingCode, string description, double weight, double deliveryFee, DelliveryAddress address, string destinationCountry, decimal customFee, int priorityLevel)
            : base(trackingCode, description, weight, deliveryFee, address, destinationCountry, customFee)
        {
            this.priorityLevel = priorityLevel;
        }
        public override double EstimatedCost
        {
            get { return base.EstimatedCost + (priorityLevel * 10); }
        }
        public sealed override void GenerateCustomsReport()
        {

            Console.WriteLine($"Generating customs report for shipment {TrackingCode} to {DestinationCountry} with custom fee {CustomFee} with priority level {PriorityLevel}");
        }

    }
}


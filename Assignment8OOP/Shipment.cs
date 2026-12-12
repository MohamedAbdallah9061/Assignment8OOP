using System;
using System.Collections.Generic;
using System.Text;
using static Assignment8OOP.Program;

namespace Assignment8OOP
{
    public class Shipment
    {
        //public string Description;
        //public double weight;
        //public decimal deliveryFee;

        // Any code outside the struct can directly access and modify these fields.
        //This allows invalid values, such as negative weight and negative delivery fees.
        //No control over how data is modified
        #region Q2
        private string? description;
        private double weight;
        private double deliveryFee;

        private string? trackingCode;

        private DelliveryAddress Destination;
        public string? TrackingCode
        {
            get { return trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }
        public string? Description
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
                if (value >= 0)
                    deliveryFee = value;
            }
        }
        public virtual double EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public override string ToString()
        {
            return $"Description: {Description}, Weight: {Weight}, Delivery Fee: {DeliveryFee}";
        }
        #endregion
        //public string Destination(DelliveryAddress address) {

        //    return $"Shipment will be delivered to: {address.GetFullAddress()}";

        //}
        public Shipment()
        {
            this.TrackingCode = "Unknown";
            this.description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 50;
            this.Destination = default;
        }
        public Shipment(string trackingCode)
        {
            this.TrackingCode = trackingCode;
            this.description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 50;
            this.Destination = default;
        }
        public Shipment(string trackingCode, string description, double weight, double deliveryFee, DelliveryAddress address)
        {
            this.TrackingCode = trackingCode;
            this.Description = description;
            this.Weight = weight;
            this.DeliveryFee = deliveryFee;
            this.Destination = address;
        }

        public void updateDeliveryFee(double newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void updateWeight(double newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }
        public void updateWeight(double newWeight, double extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
                Weight = newWeight + extraPackingWeight;
        }
        public virtual void printShipmentDetails()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        }

    }
}

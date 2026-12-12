using System;
using System.Collections.Generic;
using System.Text;
using static Assignment8OOP.Program;

namespace Assignment8OOP
{
    public class StandardShipment : Shipment
    {
        public StandardShipment() : base()
        {
        }
        public StandardShipment(string trackingCode) : base(trackingCode)

        {
        }
        public StandardShipment(string trackingCode, string description, double weight, double deliveryFee, DelliveryAddress address)
            : base(trackingCode, description, weight, deliveryFee, address)
        {
        }
    }
}

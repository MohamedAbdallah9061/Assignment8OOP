using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment8OOP
{
    public static class DeliveryHelper
    {
       public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment != null)
            {
                shipment.printShipmentDetails();
            }
       }
    }
}

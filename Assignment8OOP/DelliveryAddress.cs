using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment8OOP
{
    public struct DelliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }
        public DelliveryAddress(string city, string street, int buildingNumber)
        {
            this.City = city;
            this.Street = street;
            this.BuildingNumber = buildingNumber;
        }
        public String GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }

    }
}

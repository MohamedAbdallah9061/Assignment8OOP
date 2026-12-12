using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment8OOP
{
    public class Driver
    {
        private int DriverId;
        private string? FullName;
        private string? PhoneNumber;

        public int driverId
        {
            get { return DriverId; }
            set
            {
                if (value > 0)
                    DriverId = value;
            }
        }
        public string? fullName
        {
            get { return FullName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    FullName = value;
            }
        }

        public string? phoneNumber
        {
            get { return PhoneNumber; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    PhoneNumber = value;
            }
        }

    }
}

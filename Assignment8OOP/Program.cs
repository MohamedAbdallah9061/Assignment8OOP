using System.Security.AccessControl;
namespace Assignment8OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //a

            //Method overloading defines multiple methods with the same name
            //but different parameters(usually in the same class) for compile-time polymorphism,
            //while method overriding redefines a parent class method in a subclass
            //with the same parameters for runtime polymorphism

            //b
            //Static binding(early binding) links a method call to its implementation at compile time .
            // dynamic binding (late binding) resolves the method call at runtime based on the actual object's type in memory.



            #endregion
            #region Q2
            //a  //The sealed keyword prevents other classes from inheriting from that class
            //b  A sealed class stops any class from inheriting from it entirely,
            // sealed method prevents further subclasses from overriding that specific method while still allowing the class itself to be inherited

            //c 
            // NO,sealed method prevents further subclasses from overriding that specific method.

            #endregion
            Driver Driver = new Driver();
            Console.WriteLine("Enter Driver ID:");
            int driverId = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Driver Full Name:");
            string fullName = Console.ReadLine() ?? "";
            Console.WriteLine("Enter Driver Phone Number:");
            string phoneNumber = Console.ReadLine() ?? "";
            Driver.driverId = driverId;
            Driver.fullName = fullName;
            Driver.phoneNumber = phoneNumber;

            DeliveryCenter center = new DeliveryCenter();
            center.Driver = Driver;

            #region practical question
            Console.WriteLine("Enter Center Name:");
            string centerName = Console.ReadLine() ?? "";
           
            center.CenterName = centerName;
            StandardShipment standardShipment;
            ExpressShipment expressShipment;
            InternationalShipment internationalShipment;
            int count = 3;
            Console.WriteLine("Delivery Center Name: " + center.CenterName);
            Console.WriteLine("Driver ID: " + center.Driver.driverId);
            Console.WriteLine("Driver Full Name: " + center.Driver.fullName);
            Console.WriteLine("Driver Phone Number: " + center.Driver.phoneNumber);
            Console.WriteLine("----------------------------------------------------");
            while (count > 0)
            {
                Console.WriteLine("Enter shipment details:");
                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine() ?? "";
                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";
                Console.Write("Weight: ");
                double weight = Convert.ToDouble(Console.ReadLine());
                Console.Write("Delivery Fee: ");
                double deliveryFee = Convert.ToDouble(Console.ReadLine());
                Console.Write("Destination City: ");
                string city = Console.ReadLine() ?? "";
                Console.Write("Destination Street: ");
                string street = Console.ReadLine() ?? "";
                Console.Write("Destination Building Number: ");
                int buildingNumber = Convert.ToInt32(Console.ReadLine());

                DelliveryAddress address1 = new DelliveryAddress(city, street, buildingNumber);

                Console.WriteLine("choose the type of");
                Console.WriteLine("1-Standard");
                Console.WriteLine("2-Express");
                Console.WriteLine("3-International");
                string choose = Console.ReadLine() ?? "";
                bool success = false;
                if (choose == "1")
                {
                    standardShipment = new StandardShipment(trackingCode, description, weight, deliveryFee, address1);
                    success = center.AddShipment(standardShipment);
                }
                else if (choose == "2")
                {
                    Console.WriteLine("Enter the Extra fee:");
                    decimal extraafee = Convert.ToDecimal(Console.ReadLine());
                    expressShipment = new ExpressShipment(extraafee, trackingCode, description, weight, deliveryFee, address1);
                    success = center.AddShipment(expressShipment);
                }
                else if (choose == "3")
                {
                    Console.WriteLine("Enter the Extra fee:");
                    decimal extrafee = Convert.ToDecimal(Console.ReadLine());
                    Console.WriteLine("Enter the DestinationCountry:");
                    string destination = Console.ReadLine() ?? "";
                    internationalShipment = new InternationalShipment(trackingCode, description, weight, deliveryFee, address1, destination, extrafee);
                    success = center.AddShipment(internationalShipment);
                }

                if (success)
                {
                    Console.WriteLine("Shipment added successfully.");
                    count--;
                }
                else
                {
                    Console.WriteLine("Failed to add shipment. Delivery center is full.");
                    break;
                }
            }
            for (int i = 0; i < center.ShipmentCount; i++)
            {
                Shipment? shipmentAtPosition = center[i];
                if (center[i] != null)
                {
                    Console.WriteLine($"Shipment at position {i}:");
                    center[i]!.printShipmentDetails();
                    Console.WriteLine("---------------------------------------------------");
                    Console.WriteLine("Printing Using DeliveryHelper...");
                    DeliveryHelper.PrintShipmentDetails(center[i]!);
                    Console.WriteLine("---------------------------------------------------");
                    Console.WriteLine("1-Update Weight ");
                    string? updateChoice = Console.ReadLine() ?? "";
                    if(updateChoice == "1")
                    {
                        Console.WriteLine("Enter the new weight:");
                        double newWeight = Convert.ToDouble(Console.ReadLine());
                        center[i]!.updateWeight(newWeight);

                        Console.WriteLine("Updated Shipment Details:");
                        center[i]!.printShipmentDetails();
                        

                    }
                }
            }

            Console.WriteLine("Enter a Tracking Code to search for a shipment:");
            string? trackingCodeToSearch = Console.ReadLine() ?? "";

            if (center[trackingCodeToSearch] != null)
            {
                Console.WriteLine($"Shipment with Tracking Code {trackingCodeToSearch} found:");
                center[trackingCodeToSearch]!.printShipmentDetails();
                Console.WriteLine("-------------------------------------------------");
            }
            else
            {
                Console.WriteLine($"Shipment with Tracking Code {trackingCodeToSearch} not found.");
            }


            Console.WriteLine("Enter a Tracking Code to remove from a shipments:");
            string? trackingCodeToremove = Console.ReadLine() ?? "";
            if (center[trackingCodeToremove] != null)
            {
                Console.WriteLine($"Shipment with Tracking Code {trackingCodeToSearch} found:");
                center.RemoveShipment(trackingCodeToremove);
            }
            else
            {
                Console.WriteLine($"Shipment with Tracking Code {trackingCodeToSearch} not found.");
            }
            for (int i = 0; i < center.ShipmentCount; i++)
            {
                Shipment? shipmentAtPosition = center[i];
                if (center[i] != null)
                {
                    Console.WriteLine($"Shipment at position {i}:");
                    center[i]!.printShipmentDetails();
                }
            }



            #endregion


        }
    }
}

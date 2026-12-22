using OOP_05.Classes;
using OOP_05.Interfaces;
using System.Reflection.Metadata;

namespace OOP_05
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Theoretical

            #region  Q1 Object Copying

            //a) What happens when you assign one object variable to another object variable?
            // Copying Reference to Object , Not Creating Duplicate of the Object itself.
            //b) Does assigning one object to another create a new object? Explain.
            // Doesn't Create New Object , it Copies the Reference , So Both Variables Point to Same Object in Heap.
            //c) What is the difference between copying an object and copying its reference?
            // Copying Object    =>  creates a separate duplicate in memory.
            // Copying Reference =>  Duplicates Address to the Same Object.

            #endregion
            #region Q2 Shallow Copy vs Deep Copy

            //a) What is a Shallow Copy?
            // Creates New Outer Container While Keeping References to the Nested Objects inside it.

            //b) What is a Deep Copy?
            // Create New outer container and Recursively Copies Every Nested Object So Nothing is Shared.

            //c) What happens to reference-type members when a Shallow Copy is created?

            //d) What happens to reference-type members when a Deep Copy is created?

            //e) Give one situation where Deep Copy would be safer than Shallow Copy.
            // When Need to Modifying a Object is a Nested Object.

            #endregion
            #region Q3 Static Members
            //a) What is a static field, and how is it different from an instance field ?
            //  Static  Field => Has a Single Shared Copy across All Instances of a Type.
            // Instance Field => Belongs to an Individual Object  , So Every Instance Gets its Own Separate Copy.

            //b) What is a static method? Can a static method directly access instance members?
            // Belongs to Class itself Not to Any Specific Object Instance, So Can Call it Using Class Name Without Creating Insatnce.
            // No, it Can't Directly Access Instance Members.

            //c) What is a static constructor, and when is it executed ?
            // Initializes Class Static Data && Runs One-Time Automatically Before any Instance is Created.

            //d) What is a static class? Can you create an object from a static class?  
            // Don't Acting as a Blueprint for individual objects. 
            // No , Can't Create an Object From a Static Class

            #endregion
            #region  Q4 Extension Methods
            //a) What is an Extension Method?
            // Add New Methods to Existing Type Without Modifying its Source Code.

            //b) What keyword must be used in the first parameter of an extension method?
            // this Keyword

            //c) Where must an extension method be declared?
            // Static Class

            //d) Can an extension method access private members of the class it extends? 
            // No
            #endregion
            #region Q5 Partial Classes and Partial Methods

            //a) What is a Partial Class ?
            // Class is Split across Two or More Source Files (using the partial) and Merged into a Single Class at Compile Time.

            //b) Why would a developer split one class into multiple files?
            // Developer Splits One Class into Multiple Files to Keep Huge Classes Manageable , Reduce Git Merge Conflicts.

            //c) What is a Partial Method?
            // Method Split across Two Declarations Inside Partial class or Struct.

            //d) What happens if a declared partial method has no implementation?
            //  Declaring Signature in One Part and Optional Implementing Declaration in Another. 

            #endregion


            #endregion

            DeliveryCenter center = new DeliveryCenter();

            // a,b
            Shipment standard = new StandardShipment("Sh-101","Laptop" , 2 , 100, new DeliveryAddress("Mansoura","Toril",10));
            Console.WriteLine("------------------ Object Copying ------------------");
            Console.WriteLine();
            PrintShpimentStatus(center, standard);
            Shipment satndardCopy= standard.CopyShipment();
            Console.WriteLine(standard.PrintShipmentInfo());
            Console.WriteLine();
            Console.WriteLine(satndardCopy.PrintShipmentInfo());
            Console.WriteLine();
            Console.WriteLine("----------------------------------------------------");

            Console.WriteLine();

            // c,d
            Console.WriteLine("------------------ Shallow Copying -----------------");
            Console.WriteLine();
            Shipment express = new ExpressShipment("Sh-102", "Mobile", 1 , 150, new DeliveryAddress("Cairo","Tahrir",100) , 50);
            PrintShpimentStatus(center, express);
            Shipment expressCopy = express.ShallowCopy();
            express.Destination.City = "Giza";
            Console.WriteLine(express.PrintShipmentInfo());
            Console.WriteLine();
            Console.WriteLine(expressCopy.PrintShipmentInfo());
            Console.WriteLine();
            Console.WriteLine("----------------------------------------------------");

            Console.WriteLine();

            // e,f
            Console.WriteLine("------------------ Deep Copying --------------------");
            Console.WriteLine();
            Shipment international = new InternationalShipment("Sh-103", "TV", 7 , 120, new DeliveryAddress("Cairo","Makram",18) , 80 , "Alex");
            PrintShpimentStatus(center, international);
            Shipment internationalCopy = international.DeepCopy();
            international.Destination.City = "Port-Said";
            Console.WriteLine(international.PrintShipmentInfo());
            Console.WriteLine();
            Console.WriteLine(internationalCopy.PrintShipmentInfo());
            Console.WriteLine();
            Console.WriteLine("----------------------------------------------------");

            Console.WriteLine();

            // g,h,i
            Console.WriteLine($"Total Shipments Created = {Shipment.GetTotalShipmentsCreated()}");

            Console.WriteLine();

            // j,k,l
            DeliveryUtilities.PrintSeparator();
            DeliveryUtilities.PrintSystemTitle("Shipment Extension");
            Console.WriteLine();
            Console.WriteLine(standard.GetSummary());
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine(express.GetSummary()); ;
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine(international.GetSummary()); 
            Console.WriteLine("----------------------------------------------------");
            Console.WriteLine();

            // M
            Console.WriteLine(international.IsDelivered());

            Console.WriteLine();

            // n,o
            standard.TrackingStatusCahnge("Delivered");


        } // End Main
        public static string ReadString(string message)
        {
            string value = string.Empty;
            do
            {
                Console.Write(message);
                value = Console.ReadLine();
            } while (string.IsNullOrWhiteSpace(value));
            return value;
        }
        public static int ReadInteger(string message)
        {
            bool isParsed = true;
            int value = 0;
            do
            {
                Console.Write(message);
                isParsed = int.TryParse(Console.ReadLine(), out value);
            } while (!isParsed);
            return value;
        }

        public static double ReadDouble(string message)
        {
            bool isParsed = true;
            double value = 0;
            do
            {
                Console.Write(message);
                isParsed = double.TryParse(Console.ReadLine(), out value);
            } while (!isParsed);
            return value;
        }

        public static Shipment ReadStandardShipment()
        {
            Console.WriteLine("Enter Standard Shipment Details : ");
            string trackingCode = ReadString("Enter Tracking Code : ");
            string description = ReadString("Enter Description : ");
            double weight = ReadDouble("Enter Weight : ");
            double deliveryFee = ReadDouble("Enter Delivery Fee : ");
            string city = ReadString("Enter City : ");
            string street = ReadString("Enter Street : ");
            int buildingNumber = ReadInteger("Enter Building Number : ");
            DeliveryAddress deliveryAddress = new DeliveryAddress(city, street, buildingNumber);
            Shipment shipment = new StandardShipment(trackingCode, description, weight, deliveryFee, deliveryAddress);
            return shipment;
        }
        public static Shipment ReadExpressShipment()
        {
            Console.WriteLine("Enter Express Shipment Details : ");
            string trackingCode = ReadString("Enter Tracking Code : ");
            string description = ReadString("Enter Description : ");
            double weight = ReadDouble("Enter Weight : ");
            double deliveryFee = ReadDouble("Enter Delivery Fee : ");
            string city = ReadString("Enter City : ");
            string street = ReadString("Enter Street : ");
            int buildingNumber = ReadInteger("Enter Building Number : ");
            double extraFee = ReadDouble("Enter Extra Fee : ");
            DeliveryAddress deliveryAddress = new DeliveryAddress(city, street, buildingNumber);
            Shipment shipment = new ExpressShipment(trackingCode, description, weight, deliveryFee, deliveryAddress, extraFee);
            return shipment;
        }

        public static Shipment ReadInternationalShipment()
        {
            Console.WriteLine("Enter International Shipment Details : ");


            string trackingCode = ReadString("Enter Tracking Code : ");
            string description = ReadString("Enter Description : ");
            double weight = ReadDouble("Enter Weight : ");
            double deliveryFee = ReadDouble("Enter Delivery Fee : ");
            string city = ReadString("Enter city : ");
            string street = ReadString("Enter Street : ");
            int buildingNumber = ReadInteger("Enter Building Number : ");
            string country = ReadString("Enter Destiantion Country : ");
            double customesFees = ReadDouble("Enter Customes Fee : ");
            DeliveryAddress deliveryAddress = new DeliveryAddress(city, street, buildingNumber);
            Shipment shipment = new InternationalShipment(trackingCode, description, weight, deliveryFee, deliveryAddress, customesFees, country);
            return shipment;
        }
        public static bool PrintShpimentStatus(DeliveryCenter deliveryCenter, Shipment ShipmentToAdd)
        {
            if (deliveryCenter.AddShipment(ShipmentToAdd))
                return true;
            else
                return false;
        }






































    
    }
}

namespace GNet38_C_OOP002
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            // a) What is the difference between a class and a struct?
            // class is a reference type allaows inheritance and stores in heap
            // struct is a value type does not allow inheritance and stores in stack
            // b) Why are classes more suitable than structs for large applications?
            // because classes allows inheritance and polymorphism which makes it easier to manage large applications 
            #endregion

            #region Q2
            // a) Which class is the parent class?
            // Shipment is the parent class
            // b) Which class is the child class?
            // ExpressShipment is the child class
            // c) What members are inherited by ExpressShipment?
            // The TrackingCode
            // d) Why is inheritance better than duplicating the same code in multiple classes?
            // Inheritance allows code reusability and reduces redundancy, making the code easier.
            #endregion

            #region Part2
            #region Delivery Center

            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine();

            DeliveryCenter center = new DeliveryCenter(centerName);

            #endregion

            #region Standard Shipment

            Console.WriteLine("\n--- Enter Standard Shipment Data ---");

            Console.Write("Enter Tracking Code: ");
            string standardCode = Console.ReadLine();

            Console.Write("Enter Description: ");
            string standardDescription = Console.ReadLine();

            Console.Write("Enter Weight: ");
            double standardWeight = double.Parse(Console.ReadLine());

            Console.Write("Enter Delivery Fee: ");
            decimal standardFee = decimal.Parse(Console.ReadLine());

            Console.Write("Enter City: ");
            string standardCity = Console.ReadLine();

            Console.Write("Enter Street: ");
            string standardStreet = Console.ReadLine();

            Console.Write("Enter Building Number: ");
            int standardBuilding = int.Parse(Console.ReadLine());

            DeliveryAddress standardAddress = new DeliveryAddress(
                standardCity, standardStreet, standardBuilding);

            StandardShipment standard = new StandardShipment(
                standardCode,
                standardDescription,
                standardWeight,
                standardFee,
                standardAddress);

            #endregion

            #region Express Shipment

            Console.WriteLine("\n--- Enter Express Shipment Data ---");

            Console.Write("Enter Tracking Code: ");
            string expressCode = Console.ReadLine();

            Console.Write("Enter Description: ");
            string expressDescription = Console.ReadLine();

            Console.Write("Enter Weight: ");
            double expressWeight = double.Parse(Console.ReadLine());

            Console.Write("Enter Delivery Fee: ");
            decimal expressFee = decimal.Parse(Console.ReadLine());

            Console.Write("Enter City: ");
            string expressCity = Console.ReadLine();

            Console.Write("Enter Street: ");
            string expressStreet = Console.ReadLine();

            Console.Write("Enter Building Number: ");
            int expressBuilding = int.Parse(Console.ReadLine());

            Console.Write("Enter Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress expressAddress = new DeliveryAddress(
                expressCity, expressStreet, expressBuilding);

            ExpressShipment express = new ExpressShipment(
                expressCode,
                expressDescription,
                expressWeight,
                expressFee,
                expressAddress,
                extraFee);

            #endregion

            #region International Shipment

            Console.WriteLine("\n--- Enter International Shipment Data ---");

            Console.Write("Enter Tracking Code: ");
            string internationalCode = Console.ReadLine();

            Console.Write("Enter Description: ");
            string internationalDescription = Console.ReadLine();

            Console.Write("Enter Weight: ");
            double internationalWeight = double.Parse(Console.ReadLine());

            Console.Write("Enter Delivery Fee: ");
            decimal internationalFee = decimal.Parse(Console.ReadLine());

            Console.Write("Enter City: ");
            string internationalCity = Console.ReadLine();

            Console.Write("Enter Street: ");
            string internationalStreet = Console.ReadLine();

            Console.Write("Enter Building Number: ");
            int internationalBuilding = int.Parse(Console.ReadLine());

            Console.Write("Enter Destination Country: ");
            string destinationCountry = Console.ReadLine();

            Console.Write("Enter Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress internationalAddress = new DeliveryAddress(
                internationalCity,
                internationalStreet,
                internationalBuilding);

            InternationalShipment international = new InternationalShipment(
                internationalCode,
                internationalDescription,
                internationalWeight,
                internationalFee,
                internationalAddress,
                destinationCountry,
                customsFee);

            #endregion

            #region Add Shipments

            Console.WriteLine();

            if (center.AddShipment(standard))
                Console.WriteLine("Shipment Added Successfully.");

            if (center.AddShipment(express))
                Console.WriteLine("Shipment Added Successfully.");

            if (center.AddShipment(international))
                Console.WriteLine("Shipment Added Successfully.");

            #endregion

            #region Print All Shipments

            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine($"Delivery Center : {center.CenterName}");
            Console.WriteLine("========================================");

            for (int i = 0; i < 20; i++)
            {
                if (center[i] != null)
                {
                    center[i].PrintShipment();

                    Console.WriteLine();
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine();
                }
            }

            #endregion

            #region Search Shipment

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found Successfully.");
                Console.WriteLine("----------------------------------------");

                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            #endregion

            #region Remove Shipment

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine();

            if (center.RemoveShipment(removeCode))
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            #endregion

            #region Print Remaining Shipments

            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine($"Delivery Center : {center.CenterName}");
            Console.WriteLine("========================================");

            for (int i = 0; i < 20; i++)
            {
                if (center[i] != null)
                {
                    center[i].PrintShipment();

                    Console.WriteLine();
                    Console.WriteLine("----------------------------------------");
                    Console.WriteLine();
                }
            }

            #endregion
            #endregion
        }
    }
}

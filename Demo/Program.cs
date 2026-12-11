namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Part 01 : Theoretical Questions

            #region Question 1
            //a) DeliveryAddress is a struct (value type) - different results
            //b) Customer is a class (ref type) - same results
            #endregion

            #region Question 2
            //a) 1- no data protection when making all fields public, so anyone can enter and modify them 
            //   2- no validaton happen, may users assign negative values
            //   3- expose internal implementation as other parts of the program depend on internal fields
            //b) using private fields to protect data and public properties to control access and validation
            #endregion


            //Part 02 : Practical

            DeliveryCenter center = new DeliveryCenter();


            Console.WriteLine("=======================");


            // Read 3 Shipments

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i + 1} Information");

                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine() ?? "";

                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";

                Console.Write("Weight: ");
                decimal weight = decimal.Parse(Console.ReadLine() ?? "0");

                Console.Write("Delivery Fee: ");
                decimal deliveryFee = decimal.Parse(Console.ReadLine() ?? "0");

                Console.Write("City: ");
                string city = Console.ReadLine() ?? "";

                Console.Write("Street: ");
                string street = Console.ReadLine() ?? "";

                Console.Write("Building Number: ");
                int buildingNumber = int.Parse(Console.ReadLine() ?? "0");


                // Create Address
                DeliveryAddress address =
                    new DeliveryAddress(city, street, buildingNumber);


                // Create Shipment
                Shipment shipment = new Shipment(
                    trackingCode,
                    description,
                    weight,
                    deliveryFee,
                    address
                );


                // Add Shipment to Delivery Center
                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("Shipment added successfully!");
                }
                else
                {
                    Console.WriteLine("Delivery Center is full!");
                }
            }


            // Print Shipments Using Integer Indexer

            Console.WriteLine("\n========== ALL SHIPMENTS ==========");

            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
            }


            // Search Using String Indexer

            Console.Write("\nEnter Tracking Code to Search: ");

            string searchCode = Console.ReadLine() ?? "";

            Shipment foundShipment = center[searchCode];

            if (!string.IsNullOrEmpty(foundShipment.TrackingCode))
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }


            //  Struct Copy Behavior

            DeliveryAddress originalAddress =
                new DeliveryAddress("Cairo", "Nasr City", 15);

            // Copy the struct
            DeliveryAddress copiedAddress = originalAddress;

            // Modify the copy
            copiedAddress.City = "Alexandria";
            copiedAddress.Street = "Stanley Street";
            copiedAddress.BuildingNumber = 25;

            Console.WriteLine("Original Address:");
            Console.WriteLine(originalAddress.GetFullAddress());

            Console.WriteLine("Copied Address (Modified):");
            Console.WriteLine(copiedAddress.GetFullAddress());

        }
    }
}

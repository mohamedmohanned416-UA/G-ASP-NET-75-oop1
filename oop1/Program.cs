using SmartDeliveryManagementSystem;
using System.Drawing;

namespace oop1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region q1
            // a - Because a struct is a value type in C#, copying it creates a completely independent copy in memory. If you modify the copy, the original DeliveryAddress variable remains completely unchanged.

            // b - Assuming Customer is a class (which is standard practice), it is a reference type.Copying the variable only copies the memory address(reference), meaning both variables point to the exact same object in the heap.If one variable modifies the object, those changes will be reflected when accessing the object through the other variable. 
            #endregion


            #region q2
            // a - // 1- No Data Validation: Any external code can assign invalid data without restriction.

            // 2 - No Access Control: You cannot make a field read-only to the outside world while keeping it writable internally.

            // 3- Implementation Coupling: External code is tightly coupled to your internal data types, making it hard to change the internal structure later without breaking other parts of the application.

            // b - Private fields hide the internal data representation from the outside world. Public properties act as a protective gateway, allowing you to add validation logic inside the set accessor (like checking if a fee is greater than 0). They also allow you to create read-only properties  and keep your internal implementation flexible. 
            #endregion


            Console.WriteLine("--- Struct Copy Demonstration ---");
            DeliveryAddress originalAddress = new DeliveryAddress("Cairo", "Tahrir", 10);
            DeliveryAddress copiedAddress = originalAddress;

            copiedAddress.City = "Alexandria";

            Console.WriteLine($"Original Address: {originalAddress.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copiedAddress.GetFullAddress()}");
            Console.WriteLine("(The original did not change because structs are value types)\n");

         
            DeliveryCenter center = new DeliveryCenter();
            center.Initialize();

           
            Console.WriteLine("Enter Data for 3 Shipments");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Shipment {i + 1}:");
                Console.Write("Enter Tracking Code: ");
                string code = Console.ReadLine();

                Console.Write("Enter Description: ");
                string desc = Console.ReadLine();

                Console.Write("Enter Weight: ");
                double weight = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter Delivery Fee: ");
                decimal fee = Convert.ToDecimal(Console.ReadLine());

                Console.Write("Enter City: ");
                string city = Console.ReadLine();

                Console.Write("Enter Street: ");
                string street = Console.ReadLine();

                Console.Write("Enter Building Number: ");
                int buildingNo = Convert.ToInt32(Console.ReadLine());

                DeliveryAddress address = new DeliveryAddress(city, street, buildingNo);
                Shipment newShipment = new Shipment(code, desc, weight, fee, address);

                center.AddShipment(newShipment);
            }

            
            Console.WriteLine(" All Shipments in Center ");
            for (int i = 0; i < 3; i++)
            {
                Shipment s = center[i];
                s.PrintShipment();
            }

            
            Console.Write("Enter Tracking Code to search: ");
            string searchCode = Console.ReadLine();

           
            Shipment foundShipment = center[searchCode];

            
            if (foundShipment.TrackingCode != null)
            {
                Console.WriteLine("nShipment Found");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }
        }
    }
}
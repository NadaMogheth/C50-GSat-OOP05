namespace C50_GSat_OOP05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01 Theoretical Answers
            /*
             Q1 Object Copying
             a) The variable gets a copy of the REFERENCE, so both variables point to the same object.
             b) No, it doesn't create a new object. There is still one object in the heap with two references.
             c) Copying an object creates a new independent object. Copying a reference only creates
                another variable that points to the same object.

             Q2 Shallow Copy vs Deep Copy
             a) Shallow copy creates a new object and copies the fields as they are (value members are copied).
             b) Deep copy creates a new object AND new copies of the objects it references.
             c) In shallow copy the reference-type members are shared (both objects point to the same inner object).
             d) In deep copy the reference-type members are copied too, so each object has its own inner object.
             e) When the object contains references (like Shipment -> DeliveryAddress) and we want to change the copy
                without affecting the original.

             Q3 Static Members
             a) Static field belongs to the class and is shared by all objects (one copy). Instance field belongs
                to each object (each object has its own copy).
             b) Static method belongs to the class and is called using the class name. No, it can't directly access
                instance members (it needs an object).
             c) Static constructor initializes the static members. It runs automatically once, before the first
                use of the class (first object created or first static member accessed). It has no access modifier
                and no parameters.
             d) Static class contains only static members and can't be instantiated (no objects) and can't be inherited.

             Q4 Extension Methods
             a) A method that adds new functionality to an existing type without modifying it or inheriting from it.
             b) The "this" keyword.
             c) Inside a static class (and the method itself must be static).
             d) No, it can access only the public (and internal) members.

             Q5 Partial Classes and Partial Methods
             a) A class that is split into more than one part (file) using the "partial" keyword. The compiler merges them.
             b) To organize big classes, to separate responsibilities, and to let more than one developer work on it.
             c) A method that is declared in one part of the partial class and (optionally) implemented in another part.
             d) The compiler removes the declaration and all the calls to it, so nothing happens and there is no error.
            */
            #endregion

            #region Title
            DeliveryUtilities.PrintSystemTitle();
            // first use of Shipment : the static constructor runs automatically here (message appears once)
            Shipment.GetTotalShipmentsCreated();
            #endregion

            #region Creating Shipments
            DeliveryUtilities.PrintTitle("Creating Shipments...");

            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir", 10));
            Console.WriteLine("Standard Shipment Created");

            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Alexandria", "Corniche", 5), 30);
            Console.WriteLine("Express Shipment Created");

            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, new DeliveryAddress("Berlin", "Main", 7), "Germany", 100);
            Console.WriteLine("International Shipment Created");

            // static method : called using the class name
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            #endregion

            #region Object Copying (reference assignment + CopyShipment)
            DeliveryUtilities.PrintTitle("Object Copying");

            Shipment shipment1 = standard;
            Shipment shipment2 = shipment1;      // reference assignment : NO new object
            Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {shipment2.TrackingCode}");
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, shipment2)}");

            Shipment realCopy = shipment1.CopyShipment();   // actual copy : new object
            Console.WriteLine($"CopyShipment() Same Object : {ReferenceEquals(shipment1, realCopy)}");
            #endregion

            #region Shallow Copy
            DeliveryUtilities.PrintSubSeparator();
            Console.WriteLine("Shallow Copy");
            DeliveryUtilities.PrintSubSeparator();

            Shipment shallow = shipment1.ShallowCopy();
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {shallow.Destination.City}");
            Console.WriteLine("Changing copied shipment address...");
            shallow.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {shallow.Destination.City}");
            Console.WriteLine($"Same Shipment Object : {ReferenceEquals(shipment1, shallow)}");
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, shallow.Destination)}");

            // return the original address to Cairo before the deep copy demo
            shipment1.Destination.City = "Cairo";
            #endregion

            #region Deep Copy
            DeliveryUtilities.PrintSubSeparator();
            Console.WriteLine("Deep Copy");
            DeliveryUtilities.PrintSubSeparator();

            Shipment deep = shipment1.DeepCopy();
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {deep.Destination.City}");
            Console.WriteLine("Changing copied shipment address...");
            deep.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {deep.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, deep.Destination)}");
            #endregion

            #region Extension Methods
            DeliveryUtilities.PrintTitle("Extension Methods");

            // prepare the tracking status (no message is printed here)
            standard.SetInitialTrackingStatus("In Transit");
            express.SetInitialTrackingStatus("Out For Delivery");
            international.SetInitialTrackingStatus("Delivered");

            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());

            Console.WriteLine($"{standard.TrackingCode} Is Delivered : {standard.IsDelivered()}");
            Console.WriteLine($"{international.TrackingCode} Is Delivered : {international.IsDelivered()}");
            #endregion

            #region Tracking Status (partial method)
            DeliveryUtilities.PrintTitle("Tracking Status");
            standard.UpdateTrackingStatus("Out For Delivery");
            #endregion

            #region Static Utilities
            DeliveryUtilities.PrintTitle("Static Utilities");
            DeliveryUtilities.PrintSubSeparator();
            Console.WriteLine("Delivery Center");
            DeliveryUtilities.PrintSubSeparator();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            #endregion

            #region Partial Method
            DeliveryUtilities.PrintTitle("Partial Method");
            // declaration is in Shipment.Tracking.cs, implementation is in Shipment.cs (same Shipment class)
            international.UpdateTrackingStatus("Delivered");
            #endregion

            #region Assignment 04 functionality (DeliveryCenter)
            DeliveryUtilities.PrintTitle("Delivery Center : Cairo Center");

            DeliveryCenter center = new DeliveryCenter("Cairo Center");
            if (center.AddShipment(standard)) Console.WriteLine("Shipment Added Successfully.");
            if (center.AddShipment(express)) Console.WriteLine("Shipment Added Successfully.");
            if (center.AddShipment(international)) Console.WriteLine("Shipment Added Successfully.");

            Console.WriteLine();
            center.PrintAllShipments();

            Console.WriteLine("Search for SH002 using the tracking code indexer :");
            Shipment found = center["SH002"];
            if (found != null)
                found.PrintShipment();
            else
                Console.WriteLine("Shipment not found");

            Console.WriteLine();
            if (center.RemoveShipment("SH002"))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment not found");

            DeliveryUtilities.PrintTitle("Remaining Shipments");
            center.PrintAllShipments();
            #endregion

            DeliveryUtilities.PrintTitle("Assignment Completed");
        }
    }
}

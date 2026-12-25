using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP05
{
    public partial class Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;

        // Static field : shared between all shipment objects
        private static int TotalShipmentsCreated;

        // Static constructor : runs automatically once, before the first use of Shipment
        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        // TrackingCode : read-only from outside the class
        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        // DeliveryFee : public getter and private setter
        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        // virtual : child classes can override it
        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        // used by GetSummary() : each child class overrides it
        public virtual string ShipmentType
        {
            get { return "Shipment"; }
        }

        // First constructor : trackingCode only (default values)
        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 1))
        {
        }

        // Second constructor : all data
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination ?? new DeliveryAddress("Unknown", "Unknown", 1);

            // invalid values are ignored by the properties, so we fall back to default valid data
            if (_trackingCode == null) _trackingCode = "UNKNOWN";
            if (_description == null) _description = "Unknown";
            if (_weight <= 0) _weight = 1;
            if (_deliveryFee <= 0) _deliveryFee = 50;

            // every time a shipment is created, increment the counter
            TotalShipmentsCreated++;
        }

        // Static method : called using the class name, no object needed
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        // ---------- Object copying ----------

        // Shallow copy : new Shipment object, but Destination is the SAME DeliveryAddress object
        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        // Deep copy : new Shipment object AND new DeliveryAddress object
        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            copy.Destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);
            return copy;
        }

        // Actual copy of the current shipment (independent from the original)
        public Shipment CopyShipment()
        {
            return DeepCopy();
        }

        // Implementation of the partial method (declared in Shipment.Tracking.cs)
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }

        // prints the common data (used by the child classes too)
        protected void PrintBasicInfo()
        {
            Console.WriteLine($"Tracking Code   : {TrackingCode}");
            Console.WriteLine($"Description     : {Description}");
            Console.WriteLine($"Weight          : {Weight} KG");
            Console.WriteLine($"Delivery Fee    : {DeliveryFee} EGP");
            Console.WriteLine($"Destination     : {Destination.GetFullAddress()}");
            Console.WriteLine($"Tracking Status : {GetTrackingStatus()}");
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine("Shipment");
            Console.WriteLine();
            PrintBasicInfo();
            Console.WriteLine($"Estimated Cost  : {EstimatedCost} EGP");
        }
    }
}

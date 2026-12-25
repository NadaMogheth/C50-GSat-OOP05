using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP05
{
    // Changed from struct to class : the assignment needs to prove that two shipments
    // reference the SAME DeliveryAddress object (shallow copy) or DIFFERENT objects (deep copy)
    public class DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street} St, {City}";
        }
    }
}

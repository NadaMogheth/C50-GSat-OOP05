using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP05
{
    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                    _extraFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + ExtraFee; }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override string ShipmentType
        {
            get { return "Express"; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            PrintBasicInfo();
            Console.WriteLine($"Extra Fee       : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost  : {EstimatedCost} EGP");
        }
    }
}

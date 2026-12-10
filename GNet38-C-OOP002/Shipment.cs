using System;
using System.Collections.Generic;
using System.Text;

namespace GNet38_C_OOP002
{
    internal class Shipment
    {
        private string trackingCode;
        private string description;
        private double weight;
        private decimal deliveryFee;

        public Shipment(string trackingCode)
        {
            this.trackingCode = string.IsNullOrWhiteSpace(trackingCode)
                ? "UNKNOWN" : trackingCode;

            description = "unknown";
            weight = 1;
            deliveryFee = 50m;

            Destination = new DeliveryAddress("unknown", "unknown", 0);
        }
        public Shipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            this.trackingCode = string.IsNullOrWhiteSpace(trackingCode)
                ? "UNKNOWN" : trackingCode;

            this.description = string.IsNullOrWhiteSpace(description)
                ? "Unknown" : description;

            this.weight = weight > 0 ? weight : 1;

            this.deliveryFee = deliveryFee > 0 ? deliveryFee : 50m;

            Destination = destination;
        }
        public string TrackingCode
        {
            get { return trackingCode; }
        }
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public double Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + ((decimal)Weight * 5m);
            }
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public virtual void PrintShipment()
        {


            Console.WriteLine($"Tracking Code {TrackingCode}");

            Console.WriteLine($"Description {Description}");

            Console.WriteLine($"Weight {Weight}");

            Console.WriteLine($"Delivery Fee {DeliveryFee}");

            Console.WriteLine($"Destination {Destination.GetFullAddress()}");

            Console.WriteLine($"Estimated Cost {EstimatedCost}");
        }
    }
    internal class StandardShipment : Shipment
    {
        public StandardShipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(trackingCode, description, weight,
                   deliveryFee, destination)
        {
        }
        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment\n");

            base.PrintShipment();

            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    internal class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
            }
        }

        public ExpressShipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, description, weight,
                   deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + ((decimal)Weight * 5m)
                       + ExtraFee;
            }
        }
        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment\n");

            base.PrintShipment();

            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
    internal class InternationalShipment : Shipment
    {
        private string destinationCountry = "Unknown";
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }

        public InternationalShipment(
            string trackingCode,
            string description,
            double weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight,
                   deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + ((decimal)Weight * 5m)
                       + CustomsFee;
            }
        }
        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment\n");

            base.PrintShipment();

            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
        }
    }    

}

using System;
using System.Collections.Generic;

namespace SmartDelivery
{
    // ---------- Supporting types (from Assignment 03) ----------
    public enum DeliveryStatus { Ready, OutForDelivery, Delivered }

    public class DeliveryAddress
    {
        private string _street = "", _city = "", _country = "";

        public string Street
        {
            get => _street;
            set => _street = string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Street is required.") : value;
        }
        public string City
        {
            get => _city;
            set => _city = string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("City is required.") : value;
        }
        public string Country
        {
            get => _country;
            set => _country = string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Country is required.") : value;
        }

        public DeliveryAddress(string street, string city, string country)
        {
            Street = street; City = city; Country = country;
        }
    }

    // ---------- Interfaces ----------
    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }

    // ---------- Abstract base class ----------
    public abstract class Shipment
    {
        private string _trackingCode = "";
        private string _description = "";
        private decimal _weight;
        private decimal _deliveryFee;
        private DeliveryAddress _destination = null!;

        public string TrackingCode
        {
            get => _trackingCode;
            set => _trackingCode = string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Tracking code is required.") : value;
        }
        public string Description
        {
            get => _description;
            set => _description = string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Description is required.") : value;
        }
        public decimal Weight
        {
            get => _weight;
            set => _weight = value > 0
                ? value : throw new ArgumentException("Weight must be greater than zero.");
        }
        public decimal DeliveryFee
        {
            get => _deliveryFee;
            set => _deliveryFee = value >= 0
                ? value : throw new ArgumentException("Delivery fee cannot be negative.");
        }
        public DeliveryAddress Destination
        {
            get => _destination;
            set => _destination = value ?? throw new ArgumentNullException(nameof(value));
        }

        public DeliveryStatus Status { get; set; } = DeliveryStatus.Ready;

        protected Shipment(string trackingCode, string description, decimal weight,
                           decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        // Abstract members: every shipment type supplies its own version
        public abstract decimal EstimatedCost { get; }
        public abstract void PrintShipment();

        // Shared helper so each type's GetTrackingStatus stays consistent
        protected string StatusText() => Status switch
        {
            DeliveryStatus.Ready => $"Shipment {TrackingCode} is Ready.",
            DeliveryStatus.OutForDelivery => $"Shipment {TrackingCode} is Out for Delivery.",
            DeliveryStatus.Delivered => $"Shipment {TrackingCode} has been Delivered.",
            _ => $"Shipment {TrackingCode} has an unknown status."
        };
    }

    // ---------- Concrete shipment types ----------
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        private const decimal RatePerKg = 25m;

        public StandardShipment(string code, string description, decimal weight,
                                decimal deliveryFee, DeliveryAddress destination)
            : base(code, description, weight, deliveryFee, destination) { }

        public override decimal EstimatedCost => DeliveryFee + Weight * RatePerKg;

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment\n");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
        }

        public string GetTrackingStatus() => StatusText();
        public decimal CalculateInsurance() => EstimatedCost * 0.05m;
    }

    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        public decimal ExtraFee { get; set; }

        public ExpressShipment(string code, string description, decimal weight,
                               decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(code, description, weight, deliveryFee, destination)
        {
            if (extraFee < 0) throw new ArgumentException("Extra fee cannot be negative.");
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost => DeliveryFee + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment\n");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Extra Fee : {ExtraFee:0.##} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
        }

        public string GetTrackingStatus() => StatusText();
        public decimal CalculateInsurance() => EstimatedCost * 0.08m;
    }

    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private const decimal RatePerKg = 12m;

        public InternationalShipment(string code, string description, decimal weight,
                                     decimal deliveryFee, DeliveryAddress destination)
            : base(code, description, weight, deliveryFee, destination) { }

        public override decimal EstimatedCost => DeliveryFee + Weight * RatePerKg;

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment\n");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Destination Country : {Destination.Country}");
            Console.WriteLine($"Estimated Cost : {EstimatedCost:0.##} EGP");
        }

        public string GetTrackingStatus() => StatusText();
        public decimal CalculateInsurance() => EstimatedCost * 0.12m;
    }

    // ---------- DeliveryReport: works on interfaces only ----------
    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
            => Console.WriteLine(shipment.GetTrackingStatus());

        public static void PrintInsurance(IInsurable shipment)
        {
            string name = shipment switch
            {
                StandardShipment => "Standard Shipment Insurance",
                ExpressShipment => "Express Shipment Insurance",
                InternationalShipment => "International Shipment Insurance",
                _ => "Shipment Insurance"
            };
            Console.WriteLine($"{name} : {shipment.CalculateInsurance():F2} EGP");
        }
    }

    // ---------- DeliveryCenter (extended) ----------
    public class DeliveryCenter
    {
        private readonly List<Shipment> _shipments = new();

        public void AddShipment(Shipment shipment)
        {
            if (shipment == null) throw new ArgumentNullException(nameof(shipment));
            _shipments.Add(shipment);
        }

        public void PrintAllShipments()
        {
            foreach (Shipment s in _shipments)
            {
                s.PrintShipment();               // abstract-class polymorphism
                Console.WriteLine(new string('-', 42));
            }
        }

        public void PrintTrackingStatuses()
        {
            foreach (Shipment s in _shipments)
                if (s is ITrackable t)           // interface polymorphism
                    Console.WriteLine(t.GetTrackingStatus());
        }

        public void PrintInsuranceCosts()
        {
            foreach (Shipment s in _shipments)
                if (s is IInsurable i)
                    DeliveryReport.PrintInsurance(i);
        }
    }

    // ---------- Main ----------
    internal class Program
    {
        private static void Main()
        {
            string line = new string('=', 42);

            // a, b, c
            var standard = new StandardShipment("SH001", "Laptop", 2m, 45m,
                new DeliveryAddress("10 Tahrir St", "Cairo", "Egypt"));
            var express = new ExpressShipment("SH002", "Documents", 1m, 70m,
                new DeliveryAddress("5 Nile Corniche", "Giza", "Egypt"), 30m);
            var international = new InternationalShipment("SH003", "Camera", 5m, 200m,
                new DeliveryAddress("12 Berliner Str", "Berlin", "Germany"));

            standard.Status = DeliveryStatus.Ready;
            express.Status = DeliveryStatus.OutForDelivery;
            international.Status = DeliveryStatus.Delivered;

            // d
            var center = new DeliveryCenter();
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // e
            Console.WriteLine(line);
            Console.WriteLine("Delivery Center");
            Console.WriteLine(line + "\n");
            center.PrintAllShipments();

            // f
            Console.WriteLine(line);
            Console.WriteLine("Tracking Status");
            center.PrintTrackingStatuses();

            // g
            Console.WriteLine(line);
            Console.WriteLine("Insurance");
            center.PrintInsuranceCosts();

            // h
            ITrackable[] trackables = { standard, express, international };
            foreach (ITrackable t in trackables)
                DeliveryReport.PrintShipment(t);

            // i
            IInsurable[] insurables = { standard, express, international };
            foreach (IInsurable i in insurables)
                DeliveryReport.PrintInsurance(i);

            Console.WriteLine(line);
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
        }
    }
}
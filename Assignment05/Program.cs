using System;

#region Part 01 - Theoretical Questions

// Q1 Object Copying
//
// a) When you assign one object variable to another (shipment2 = shipment1), only the reference (address)
//    stored in the variable is copied. Both variables now point to the same object on the Heap.
//
// b) No. Assignment does not create a new object. There is still only one object in memory,
//    with two variables referring to it, so a change made through one variable is seen through the other.
//
// c) Copying the reference copies only the address, so both variables share the same object.
//    Copying the object creates a new object in memory with its own copy of the data,
//    so the original and the copy are two different objects.

// Q2 Shallow Copy vs Deep Copy
//
// a) A Shallow Copy creates a new object and copies all value-type fields.
//    For reference-type fields, only the references are copied. It is created with MemberwiseClone().
//
// b) A Deep Copy creates a new object and also creates new copies of all nested (reference-type) objects,
//    so the original and the copy are completely independent.
//
// c) In a Shallow Copy, reference-type members are shared: the original and the copy point to the
//    same nested objects, so changing a nested object through the copy also changes the original.
//
// d) In a Deep Copy, new objects are created for the reference-type members, so each object has its own
//    nested objects, and changing them in the copy does not affect the original.
//
// e) When the copy will be modified independently. For example, copying a shipment to send it to a new
//    address: with a Shallow Copy, changing the copy's address would also change the original shipment's
//    address, but with a Deep Copy the original address stays unchanged.

// Q3 Static Members
//
// a) A static field belongs to the class, not to any object. There is only one copy of it, shared by all
//    objects, and it is accessed using the class name. An instance field belongs to each object, and every
//    object has its own separate copy of it.
//
// b) A static method belongs to the class and is called using the class name, without creating an object.
//    No, a static method cannot access instance members directly, because it does not belong to any object
//    (and it cannot use this or base).
//
// c) A static constructor initializes the static members of a class. It has no access modifier and no
//    parameters, and it cannot be called manually. It runs once, automatically, before the first static
//    member is used or the first object is created.
//
// d) A static class is a class declared with the static keyword that is used to group related static
//    members, such as utility/helper methods. All of its members must be static.
//    No, you cannot create an object from a static class.

// Q4 Extension Methods
//
// a) An Extension Method lets you add a new method to an existing type without modifying the original
//    type or creating a derived type. It is called as if it were an instance method of that type.
//
// b) The this keyword must be used before the first parameter, for example: (this string value).
//
// c) It must be declared as a static method inside a static class.
//
// d) No. An extension method cannot access private or protected members of the class it extends,
//    because it is not actually part of that class.

// Q5 Partial Classes and Partial Methods
//
// a) A Partial Class is a class whose definition is split into multiple files using the partial keyword.
//    All parts are combined by the compiler into one single class.
//
// b) To organize large classes across multiple files, to separate auto-generated code from custom code,
//    to let different team members or tools work on the same class without modifying the original file,
//    and to improve maintainability and readability.
//
// c) A Partial Method is a method declared without an implementation in one part of a partial class,
//    and it can optionally be implemented in another part of the same class.
//
// d) If a partial method has no implementation, the compiler removes the declaration and all calls to it,
//    so the program still compiles and runs normally.

#endregion

namespace SmartDeliveryManagementSystem
{
    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }

    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber)
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber)
        {
            TrackingStatus = "In Transit";
        }

        public override string ShipmentType
        {
            get { return "Standard"; }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            PrintBasicInfo();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }

    public class ExpressShipment : Shipment, ITrackable, IInsurable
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

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber)
        {
            ExtraFee = extraFee;
            TrackingStatus = "Out For Delivery";
        }

        public override string ShipmentType
        {
            get { return "Express"; }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            PrintBasicInfo();
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }

    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string _destinationCountry = "Unknown";
        private decimal _customsFee;

        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                    _customsFee = value;
            }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
            TrackingStatus = "Delivered";
        }

        public override string ShipmentType
        {
            get { return "International"; }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            PrintBasicInfo();
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report : {TrackingCode} | {DestinationCountry} | Customs Fee {CustomsFee} EGP");
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
    }

    public class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"Insurance : {shipment.CalculateInsurance():F2} EGP");
        }
    }

    public class DeliveryCenter
    {
        private string _centerName = "Unknown";
        private Shipment?[] _shipments = new Shipment?[20];

        public string CenterName
        {
            get { return _centerName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _centerName = value;
            }
        }

        public Driver? Driver { get; set; }

        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= _shipments.Length)
                    return null;

                return _shipments[index];
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                    _shipments[index] = value;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return null;

                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i]?.TrackingCode == trackingCode)
                        return _shipments[i];
                }

                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i]?.TrackingCode == trackingCode)
                {
                    _shipments[i] = null;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            foreach (Shipment? shipment in _shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    DeliveryUtilities.PrintSubSeparator();
                }
            }
        }

        public void PrintTrackingStatuses()
        {
            foreach (ITrackable? shipment in _shipments)
            {
                if (shipment != null)
                    Console.WriteLine(shipment.GetTrackingStatus());
            }
        }
    }

    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }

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
            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }
    }

    public sealed class CompletedShipment : Shipment, ITrackable
    {
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber)
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber)
        {
            TrackingStatus = "Completed";
        }

        public override string ShipmentType
        {
            get { return "Completed"; }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            PrintBasicInfo();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber, destinationCountry, customsFee)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"Priority Customs Report : {TrackingCode} | {DestinationCountry} | Customs Fee {CustomsFee} EGP | Fast Clearance");
        }
    }

    #region Question 7
    public static class DeliveryUtilities
    {
        public static void PrintSeparator()
        {
            Console.WriteLine("==========================================");
        }

        public static void PrintSubSeparator()
        {
            Console.WriteLine("------------------------------------------");
        }

        public static void PrintSystemTitle(string title)
        {
            PrintSeparator();
            Console.WriteLine(title);
            PrintSeparator();
        }

        public static void PrintSubTitle(string title)
        {
            PrintSubSeparator();
            Console.WriteLine(title);
            PrintSubSeparator();
        }
    }
    #endregion

    #region Question 8
    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            return $"{shipment.TrackingCode} | {shipment.ShipmentType} | {shipment.Weight} KG | {shipment.TrackingStatus}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return shipment.TrackingStatus == "Delivered";
        }
    }
    #endregion

    #region Question 11
    class Program
    {
        static void Main(string[] args)
        {
            DeliveryUtilities.PrintSystemTitle("Smart Delivery Management System");

            DeliveryUtilities.PrintSystemTitle("Creating Shipments...");
            StandardShipment standardShipment = new StandardShipment("SH001", "Laptop", 3, 80, "Cairo", "Tahrir Street", 15);
            Console.WriteLine("Standard Shipment Created");
            ExpressShipment expressShipment = new ExpressShipment("SH002", "Mobile Phone", 2, 60, "Giza", "Haram Street", 10, 30);
            Console.WriteLine("Express Shipment Created");
            InternationalShipment internationalShipment = new InternationalShipment("SH003", "Television", 8, 120, "Alexandria", "Corniche Street", 5, "Germany", 100);
            Console.WriteLine("International Shipment Created");
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            DeliveryUtilities.PrintSystemTitle("Object Copying");
            Shipment shipment1 = standardShipment;
            Shipment shipment2 = shipment1;
            Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {shipment2.TrackingCode}");
            Console.WriteLine($"Same Object : {shipment1 == shipment2}");
            Shipment copiedShipment = shipment1.CopyShipment();
            Console.WriteLine($"Copied Shipment : {copiedShipment.TrackingCode}");
            Console.WriteLine($"Same Object As Copy : {shipment1 == copiedShipment}");

            DeliveryUtilities.PrintSubTitle("Shallow Copy");
            Shipment shallowCopy = shipment1.ShallowCopy();
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {shallowCopy.Destination.City}");
            Console.WriteLine("Changing copied shipment address...");
            shallowCopy.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {shallowCopy.Destination.City}");
            Console.WriteLine($"Same Shipment Object : {shipment1 == shallowCopy}");
            Console.WriteLine($"Same DeliveryAddress Object : {shipment1.Destination == shallowCopy.Destination}");
            Console.WriteLine("Restoring original address to Cairo...");
            shallowCopy.Destination.City = "Cairo";

            DeliveryUtilities.PrintSubTitle("Deep Copy");
            Shipment deepCopy = shipment1.DeepCopy();
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {deepCopy.Destination.City}");
            Console.WriteLine("Changing copied shipment address...");
            deepCopy.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {deepCopy.Destination.City}");
            Console.WriteLine($"Same Shipment Object : {shipment1 == deepCopy}");
            Console.WriteLine($"Same DeliveryAddress Object : {shipment1.Destination == deepCopy.Destination}");

            DeliveryUtilities.PrintSystemTitle("Extension Methods");
            Console.WriteLine(standardShipment.GetSummary());
            Console.WriteLine(expressShipment.GetSummary());
            Console.WriteLine(internationalShipment.GetSummary());
            Console.WriteLine($"{standardShipment.TrackingCode} Is Delivered : {standardShipment.IsDelivered()}");
            Console.WriteLine($"{internationalShipment.TrackingCode} Is Delivered : {internationalShipment.IsDelivered()}");

            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            standardShipment.UpdateTrackingStatus("Out For Delivery");

            DeliveryUtilities.PrintSystemTitle("Static Utilities");
            DeliveryUtilities.PrintSubTitle("Delivery Center");
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            DeliveryUtilities.PrintSystemTitle("Partial Method");
            standardShipment.UpdateTrackingStatus("Delivered");
            Console.WriteLine(standardShipment.GetSummary());
            Console.WriteLine($"{standardShipment.TrackingCode} Is Delivered : {standardShipment.IsDelivered()}");

            DeliveryUtilities.PrintSystemTitle("Assignment 04 Functionality");

            DeliveryCenter center = new DeliveryCenter();
            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);

            DeliveryUtilities.PrintSystemTitle("Delivery Center");
            center.PrintAllShipments();

            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            center.PrintTrackingStatuses();

            DeliveryUtilities.PrintSystemTitle("Insurance");
            Console.WriteLine($"Standard Shipment Insurance : {standardShipment.CalculateInsurance():F2} EGP");
            Console.WriteLine($"Express Shipment Insurance : {expressShipment.CalculateInsurance():F2} EGP");
            Console.WriteLine($"International Shipment Insurance : {internationalShipment.CalculateInsurance():F2} EGP");

            DeliveryReport report = new DeliveryReport();

            DeliveryUtilities.PrintSystemTitle("Tracking Status Using ITrackable[]");
            ITrackable[] trackables = { standardShipment, expressShipment, internationalShipment };
            foreach (ITrackable trackable in trackables)
            {
                report.PrintShipment(trackable);
            }

            DeliveryUtilities.PrintSystemTitle("Insurance Using IInsurable[]");
            IInsurable[] insurables = { standardShipment, expressShipment, internationalShipment };
            foreach (IInsurable insurable in insurables)
            {
                report.PrintInsurance(insurable);
            }

            DeliveryUtilities.PrintSystemTitle("Driver (Aggregation)");
            Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");
            center.CenterName = "Cairo Center";
            center.Driver = driver;
            Console.WriteLine($"Center : {center.CenterName}");
            Console.WriteLine($"Driver : {center.Driver?.FullName} - {center.Driver?.PhoneNumber}");

            DeliveryUtilities.PrintSystemTitle("Destination (Composition)");
            Console.WriteLine($"{standardShipment.TrackingCode} : {standardShipment.Destination.GetFullAddress()}");

            DeliveryUtilities.PrintSystemTitle("Printing Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(expressShipment);
            Console.WriteLine("Express Shipment Printed Successfully.");

            DeliveryUtilities.PrintSystemTitle("Updating Weight...");
            Console.WriteLine($"Original Weight : {standardShipment.Weight} KG");
            standardShipment.UpdateWeight(5);
            Console.WriteLine($"Updated Weight : {standardShipment.Weight} KG");
            standardShipment.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standardShipment.Weight} KG");

            DeliveryUtilities.PrintSystemTitle("Indexers...");
            Console.WriteLine($"Shipment At Index 0 : {center[0]?.TrackingCode}");
            Shipment? foundShipment = center["SH003"];
            if (foundShipment != null)
                Console.WriteLine($"Shipment Found : {foundShipment.TrackingCode} - {foundShipment.Description}");
            else
                Console.WriteLine("Shipment Not Found.");

            DeliveryUtilities.PrintSystemTitle("Sealed Class...");
            CompletedShipment completedShipment = new CompletedShipment("SH004", "Headphones", 1, 40, "Cairo", "Abbas Street", 7);
            completedShipment.PrintShipment();
            Console.WriteLine(completedShipment.GetTrackingStatus());

            DeliveryUtilities.PrintSystemTitle("Sealed Method...");
            InternationalShipment priorityShipment = new PriorityInternationalShipment("SH005", "Documents", 1, 150, "Cairo", "Nile Street", 3, "France", 50);
            internationalShipment.GenerateCustomsReport();
            priorityShipment.GenerateCustomsReport();

            DeliveryUtilities.PrintSystemTitle("Removing Shipment...");
            if (center.RemoveShipment("SH002"))
                Console.WriteLine("Shipment SH002 Removed Successfully.");
            else
                Console.WriteLine("Shipment Not Found.");
            center.PrintTrackingStatuses();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            DeliveryUtilities.PrintSystemTitle("Assignment Completed");
        }
    }
    #endregion
}


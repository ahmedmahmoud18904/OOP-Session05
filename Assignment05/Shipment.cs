using System;

namespace SmartDeliveryManagementSystem
{
    public abstract partial class Shipment
    {
        private string _trackingCode = "Unknown";
        private string _description = "Unknown";
        private decimal _weight = 1;
        private decimal _deliveryFee = 50;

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

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; private set; }

        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, "Unknown", "Unknown", 0)
        {
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = new DeliveryAddress(city, street, buildingNumber);
            TotalShipmentsCreated++;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (packingWeight >= 0)
                Weight = newWeight + packingWeight;
        }

        protected void PrintBasicInfo()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
        }

        public abstract decimal EstimatedCost { get; }

        public abstract void PrintShipment();

        #region Question 1
        public Shipment CopyShipment()
        {
            return DeepCopy();
        }
        #endregion

        #region Question 2
        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }
        #endregion

        #region Question 3
        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)this.MemberwiseClone();
            copy.Destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);
            return copy;
        }
        #endregion

        #region Question 4
        public static int TotalShipmentsCreated;
        #endregion

        #region Question 5
        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }
        #endregion

        #region Question 6
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }
        #endregion

        #region Question 8
        public abstract string ShipmentType { get; }
        #endregion

        #region Question 10
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
        #endregion
    }
}

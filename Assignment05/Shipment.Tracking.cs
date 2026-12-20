using System;

namespace SmartDeliveryManagementSystem
{
    #region Question 9
    public abstract partial class Shipment : ITrackable
    {
        private string _trackingStatus = "Ready";

        public string TrackingStatus
        {
            get { return _trackingStatus; }
            protected set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingStatus = value;
            }
        }

        public string GetTrackingStatus()
        {
            if (TrackingStatus == "Delivered")
                return $"Shipment {TrackingCode} has been Delivered.";
            else
                return $"Shipment {TrackingCode} is {TrackingStatus}.";
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (!string.IsNullOrWhiteSpace(newStatus))
            {
                TrackingStatus = newStatus;
                OnTrackingStatusChanged(newStatus);
            }
        }

        #region Question 10
        partial void OnTrackingStatusChanged(string newStatus);
        #endregion
    }
    #endregion
}

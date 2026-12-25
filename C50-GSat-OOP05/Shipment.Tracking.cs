using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP05
{
    // second part of the same Shipment class : tracking-related members
    public partial class Shipment
    {
        private string _trackingStatus = "Pending";

        // Partial method declaration (the implementation is in Shipment.cs)
        partial void OnTrackingStatusChanged(string newStatus);

        public string GetTrackingStatus()
        {
            return _trackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                return;

            _trackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        // sets the status without printing the "changed" message (used when preparing the data)
        public void SetInitialTrackingStatus(string status)
        {
            if (!string.IsNullOrWhiteSpace(status))
                _trackingStatus = status;
        }
    }
}

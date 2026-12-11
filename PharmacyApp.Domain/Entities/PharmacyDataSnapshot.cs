using System;
using System.Collections.Generic;

namespace PharmacyApp.Domain.Entities
{
    /// <summary>
    /// Serializable snapshot representing the persistent application state across restarts.
    /// </summary>
    public class PharmacyDataSnapshot
    {
        public List<Medicine> Medicines { get; set; } = new();
        public List<Sale> Sales { get; set; } = new();
        public List<Prescription> Prescriptions { get; set; } = new();
        public List<Prescription> PendingQueue { get; set; } = new();
        public DateTime SavedAtUtc { get; set; } = DateTime.UtcNow;
    }
}

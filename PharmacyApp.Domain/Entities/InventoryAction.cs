using System;

namespace PharmacyApp.Domain.Entities
{
    public enum InventoryActionType
    {
        Add,
        Update,
        Delete
    }

    /// <summary>
    /// Captures an immutable-intent snapshot of an inventory change for LIFO undo processing.
    /// </summary>
    public class InventoryAction
    {
        public InventoryActionType ActionType { get; set; }
        public Medicine? BeforeSnapshot { get; set; }
        public Medicine? AfterSnapshot { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string Description { get; set; } = string.Empty;
    }
}

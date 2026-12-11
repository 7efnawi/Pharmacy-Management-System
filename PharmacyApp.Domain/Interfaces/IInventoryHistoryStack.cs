using PharmacyApp.Domain.Entities;

namespace PharmacyApp.Domain.Interfaces
{
    /// <summary>
    /// LIFO (Last-In, First-Out) undo history stack contract for inventory mutations.
    /// </summary>
    public interface IInventoryHistoryStack
    {
        int Count { get; }
        bool CanUndo { get; }
        void Push(InventoryAction action);
        InventoryAction? Peek();
        InventoryAction? Pop();
        void Clear();
    }
}

using System.Collections.Generic;
using PharmacyApp.Domain.Entities;

namespace PharmacyApp.Domain.Interfaces
{
    /// <summary>
    /// FIFO (First-In, First-Out) dispensing queue contract for pending prescriptions.
    /// </summary>
    public interface IPrescriptionDispenseQueue
    {
        int Count { get; }
        void Enqueue(Prescription prescription);
        Prescription? Peek();
        Prescription? Dequeue();
        IReadOnlyList<Prescription> GetPending();
        void Clear();
        void LoadAll(IEnumerable<Prescription> prescriptions);
    }
}

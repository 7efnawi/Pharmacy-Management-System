using System;
using System.Collections.Generic;
using PharmacyApp.Domain.Entities;
using PharmacyApp.Domain.Interfaces;

namespace PharmacyApp.Domain.DataStructures
{
    /// <summary>
    /// Thread-safe FIFO Queue managing prescriptions waiting to be dispensed at the counter.
    /// Uses Queue&lt;Prescription&gt; for O(1) Enqueue/Dequeue alongside a HashSet for duplicate-ID protection.
    /// </summary>
    public class PrescriptionDispenseQueue : IPrescriptionDispenseQueue
    {
        private readonly Queue<Prescription> _queue = new();
        private readonly HashSet<string> _queuedIds = new(StringComparer.OrdinalIgnoreCase);
        private readonly object _lock = new();

        public int Count
        {
            get
            {
                lock (_lock)
                {
                    return _queue.Count;
                }
            }
        }

        public void Enqueue(Prescription prescription)
        {
            if (prescription is null) throw new ArgumentNullException(nameof(prescription));

            lock (_lock)
            {
                if (!string.IsNullOrWhiteSpace(prescription.PrescriptionId) &&
                    !_queuedIds.Add(prescription.PrescriptionId))
                {
                    return;
                }

                _queue.Enqueue(prescription);
            }
        }

        public Prescription? Peek()
        {
            lock (_lock)
            {
                return _queue.Count > 0 ? _queue.Peek() : null;
            }
        }

        public Prescription? Dequeue()
        {
            lock (_lock)
            {
                if (_queue.Count == 0)
                {
                    return null;
                }

                var next = _queue.Dequeue();
                if (!string.IsNullOrWhiteSpace(next.PrescriptionId))
                {
                    _queuedIds.Remove(next.PrescriptionId);
                }

                return next;
            }
        }

        public IReadOnlyList<Prescription> GetPending()
        {
            lock (_lock)
            {
                return _queue.ToArray();
            }
        }

        public void Clear()
        {
            lock (_lock)
            {
                _queue.Clear();
                _queuedIds.Clear();
            }
        }

        public void LoadAll(IEnumerable<Prescription> prescriptions)
        {
            if (prescriptions is null) throw new ArgumentNullException(nameof(prescriptions));

            lock (_lock)
            {
                _queue.Clear();
                _queuedIds.Clear();

                foreach (var rx in prescriptions)
                {
                    if (rx is null) continue;
                    if (!string.IsNullOrWhiteSpace(rx.PrescriptionId) && !_queuedIds.Add(rx.PrescriptionId))
                    {
                        continue;
                    }
                    _queue.Enqueue(rx);
                }
            }
        }
    }
}

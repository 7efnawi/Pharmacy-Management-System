using System;
using System.Collections.Generic;
using System.Linq;
using PharmacyApp.Domain.Entities;
using PharmacyApp.Domain.Interfaces;

namespace PharmacyApp.Domain.Repositories
{
    public class InMemoryPrescriptionRepository : IPrescriptionRepository
    {
        private readonly List<Prescription> _prescriptions = new();
        private readonly Dictionary<string, Prescription> _byId = new(StringComparer.OrdinalIgnoreCase);
        private int _nextSequence = 1;
        private readonly object _lock = new();

        public void Add(Prescription prescription)
        {
            if (prescription is null) throw new ArgumentNullException(nameof(prescription));

            lock (_lock)
            {
                if (string.IsNullOrWhiteSpace(prescription.PrescriptionId))
                {
                    prescription.PrescriptionId = GenerateNextId();
                }

                if (_byId.TryGetValue(prescription.PrescriptionId, out var existing))
                {
                    _prescriptions.Remove(existing);
                }
                _prescriptions.Add(prescription);
                _byId[prescription.PrescriptionId] = prescription;
            }
        }

        public Prescription? GetById(string prescriptionId)
        {
            if (string.IsNullOrWhiteSpace(prescriptionId)) return null;

            lock (_lock)
            {
                return _byId.TryGetValue(prescriptionId, out var prescription) ? prescription : null;
            }
        }

        public IEnumerable<Prescription> GetAll()
        {
            lock (_lock)
            {
                return _prescriptions.ToList();
            }
        }

        public void LoadAll(IEnumerable<Prescription> prescriptions)
        {
            if (prescriptions is null) throw new ArgumentNullException(nameof(prescriptions));

            lock (_lock)
            {
                _prescriptions.Clear();
                _byId.Clear();

                foreach (var rx in prescriptions)
                {
                    if (rx is null) continue;
                    if (string.IsNullOrWhiteSpace(rx.PrescriptionId))
                    {
                        rx.PrescriptionId = GenerateNextId();
                    }
                    if (_byId.TryGetValue(rx.PrescriptionId, out var existing))
                    {
                        _prescriptions.Remove(existing);
                    }
                    _prescriptions.Add(rx);
                    _byId[rx.PrescriptionId] = rx;
                }

                _nextSequence = IdSequenceHelper.NextSequenceAfter(_byId.Keys, "RX-");
            }
        }

        private string GenerateNextId()
        {
            string candidate;
            do
            {
                candidate = $"RX-{_nextSequence++:D4}";
            } while (_byId.ContainsKey(candidate));

            return candidate;
        }
    }
}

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

using System;
using System.Collections.Generic;
using System.Linq;
using PharmacyApp.Domain.Entities;
using PharmacyApp.Domain.Interfaces;

namespace PharmacyApp.Domain.Repositories
{
    public class InMemoryMedicineRepository : IMedicineRepository
    {
        private readonly List<Medicine> _medicines = new();
        private readonly Dictionary<string, Medicine> _byId = new(StringComparer.OrdinalIgnoreCase);
        private int _nextSequence = 1;
        private readonly object _lock = new();

        public InMemoryMedicineRepository(bool seedSampleData = false)
        {
            if (seedSampleData)
            {
                SeedDefaults();
            }
        }

        public void Add(Medicine medicine)
        {
            if (medicine is null) throw new ArgumentNullException(nameof(medicine));

            lock (_lock)
            {
                if (string.IsNullOrWhiteSpace(medicine.MedicineId))
                {
                    medicine.MedicineId = GenerateNextId();
                }

                if (_byId.TryGetValue(medicine.MedicineId, out var existing))
                {
                    _medicines.Remove(existing);
                }
                _medicines.Add(medicine);
                _byId[medicine.MedicineId] = medicine;
            }
        }

        public void Update(Medicine medicine)
        {
            if (medicine is null) throw new ArgumentNullException(nameof(medicine));

            lock (_lock)
            {
                if (_byId.TryGetValue(medicine.MedicineId, out var existing))
                {
                    existing.Name = medicine.Name;
                    existing.Category = medicine.Category;
                    existing.Manufacturer = medicine.Manufacturer;
                    existing.Price = medicine.Price;
                    existing.StockQuantity = medicine.StockQuantity;
                    existing.MinStockLevel = medicine.MinStockLevel;
                    existing.ExpiryDate = medicine.ExpiryDate;
                    existing.Unit = medicine.Unit;
                }
            }
        }

        public void Delete(string medicineId)
        {
            if (string.IsNullOrWhiteSpace(medicineId)) return;

            lock (_lock)
            {
                if (_byId.TryGetValue(medicineId, out var existing))
                {
                    _byId.Remove(medicineId);
                    _medicines.Remove(existing);
                }
            }
        }

        public Medicine? GetById(string medicineId)
        {
            if (string.IsNullOrWhiteSpace(medicineId)) return null;

            lock (_lock)
            {
                return _byId.TryGetValue(medicineId, out var medicine) ? medicine : null;
            }
        }

        public IEnumerable<Medicine> GetAll()
        {
            lock (_lock)
            {
                return _medicines.ToList();
            }
        }

        public IEnumerable<Medicine> Search(string query)
        {
            lock (_lock)
            {
                if (string.IsNullOrWhiteSpace(query))
                {
                    return _medicines.ToList();
                }

                var q = query.Trim().ToLowerInvariant();
                return _medicines.Where(m =>
                    m.Name.ToLowerInvariant().Contains(q) ||
                    m.Category.ToLowerInvariant().Contains(q) ||
                    m.MedicineId.ToLowerInvariant().Contains(q)
                ).ToList();
            }
        }

        public IEnumerable<Medicine> GetLowStock()
        {
            lock (_lock)
            {
                return _medicines.Where(m => m.IsLowStock).ToList();
            }
        }

        public IEnumerable<Medicine> GetExpiringSoon(int withinDays = 30)
        {
            lock (_lock)
            {
                var threshold = DateTime.Now.AddDays(withinDays);
                return _medicines.Where(m => m.ExpiryDate <= threshold && m.ExpiryDate > DateTime.Now).ToList();
            }
        }

        public void LoadAll(IEnumerable<Medicine> medicines)
        {
            if (medicines is null) throw new ArgumentNullException(nameof(medicines));

            lock (_lock)
            {
                _medicines.Clear();
                _byId.Clear();

                foreach (var med in medicines)
                {
                    if (med is null) continue;
                    if (string.IsNullOrWhiteSpace(med.MedicineId))
                    {
                        med.MedicineId = GenerateNextId();
                    }
                    if (_byId.TryGetValue(med.MedicineId, out var existing))
                    {
                        _medicines.Remove(existing);
                    }
                    _medicines.Add(med);
                    _byId[med.MedicineId] = med;
                }

                _nextSequence = IdSequenceHelper.NextSequenceAfter(_byId.Keys, "MED-");
            }
        }

        private string GenerateNextId()
        {
            string candidate;
            do
            {
                candidate = $"MED-{_nextSequence++:D3}";
            } while (_byId.ContainsKey(candidate));

            return candidate;
        }

        private void SeedDefaults()
        {
            LoadAll(new[]
            {
                new Medicine { MedicineId = "MED-001", Name = "Panadol Extra 500mg", Category = "Analgesic", Manufacturer = "GSK", Price = 18.00m, StockQuantity = 120, MinStockLevel = 25, ExpiryDate = DateTime.Now.AddMonths(18), Unit = "Box" },
                new Medicine { MedicineId = "MED-002", Name = "Amoxicillin 500mg", Category = "Antibiotic", Manufacturer = "MedicalUnion", Price = 32.50m, StockQuantity = 8, MinStockLevel = 20, ExpiryDate = DateTime.Now.AddMonths(10), Unit = "Strip" }, // Low Stock
                new Medicine { MedicineId = "MED-003", Name = "Augmentin 1g", Category = "Antibiotic", Manufacturer = "GSK", Price = 95.00m, StockQuantity = 15, MinStockLevel = 10, ExpiryDate = DateTime.Now.AddDays(20), Unit = "Box" }, // Expiring Soon
                new Medicine { MedicineId = "MED-004", Name = "Cataflam 50mg", Category = "NSAID", Manufacturer = "Novartis", Price = 28.00m, StockQuantity = 60, MinStockLevel = 15, ExpiryDate = DateTime.Now.AddMonths(24), Unit = "Box" },
                new Medicine { MedicineId = "MED-005", Name = "Concor 5mg", Category = "Cardiovascular", Manufacturer = "Merck", Price = 45.00m, StockQuantity = 5, MinStockLevel = 15, ExpiryDate = DateTime.Now.AddMonths(12), Unit = "Box" } // Low Stock
            });
        }
    }
}

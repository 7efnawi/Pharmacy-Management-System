using System;
using System.Collections.Generic;
using System.Linq;
using PharmacyApp.Domain.Entities;
using PharmacyApp.Domain.Interfaces;

namespace PharmacyApp.Domain.Repositories
{
    public class InMemorySaleRepository : ISaleRepository
    {
        private readonly List<Sale> _sales = new();
        private readonly Dictionary<string, Sale> _byId = new(StringComparer.OrdinalIgnoreCase);
        private int _nextSequence = 1;
        private readonly object _lock = new();

        public void Add(Sale sale)
        {
            if (sale is null) throw new ArgumentNullException(nameof(sale));

            lock (_lock)
            {
                if (string.IsNullOrWhiteSpace(sale.SaleId))
                {
                    sale.SaleId = GenerateNextId();
                }

                if (_byId.TryGetValue(sale.SaleId, out var existing))
                {
                    _sales.Remove(existing);
                }
                _sales.Add(sale);
                _byId[sale.SaleId] = sale;
            }
        }

        public Sale? GetById(string saleId)
        {
            if (string.IsNullOrWhiteSpace(saleId)) return null;

            lock (_lock)
            {
                return _byId.TryGetValue(saleId, out var sale) ? sale : null;
            }
        }

        public IEnumerable<Sale> GetAll()
        {
            lock (_lock)
            {
                return _sales.ToList();
            }
        }

        public void LoadAll(IEnumerable<Sale> sales)
        {
            if (sales is null) throw new ArgumentNullException(nameof(sales));

            lock (_lock)
            {
                _sales.Clear();
                _byId.Clear();

                foreach (var sale in sales)
                {
                    if (sale is null) continue;
                    if (string.IsNullOrWhiteSpace(sale.SaleId))
                    {
                        sale.SaleId = GenerateNextId();
                    }
                    if (_byId.TryGetValue(sale.SaleId, out var existing))
                    {
                        _sales.Remove(existing);
                    }
                    _sales.Add(sale);
                    _byId[sale.SaleId] = sale;
                }

                _nextSequence = IdSequenceHelper.NextSequenceAfter(_byId.Keys, "SAL-");
            }
        }

        private string GenerateNextId()
        {
            string candidate;
            do
            {
                candidate = $"SAL-{_nextSequence++:D4}";
            } while (_byId.ContainsKey(candidate));

            return candidate;
        }
    }
}

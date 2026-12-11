using System;
using System.Collections.Generic;
using PharmacyApp.Domain.Entities;
using PharmacyApp.Domain.Interfaces;

namespace PharmacyApp.Domain.DataStructures
{
    /// <summary>
    /// Thread-safe LIFO Stack recording inventory operations for instant Undo rollback.
    /// </summary>
    public class InventoryHistoryStack : IInventoryHistoryStack
    {
        private readonly Stack<InventoryAction> _history = new();
        private readonly object _lock = new();

        public int Count
        {
            get
            {
                lock (_lock)
                {
                    return _history.Count;
                }
            }
        }

        public bool CanUndo
        {
            get
            {
                lock (_lock)
                {
                    return _history.Count > 0;
                }
            }
        }

        public void Push(InventoryAction action)
        {
            if (action is null) throw new ArgumentNullException(nameof(action));

            lock (_lock)
            {
                _history.Push(action);
            }
        }

        public InventoryAction? Peek()
        {
            lock (_lock)
            {
                return _history.Count > 0 ? _history.Peek() : null;
            }
        }

        public InventoryAction? Pop()
        {
            lock (_lock)
            {
                return _history.Count > 0 ? _history.Pop() : null;
            }
        }

        public void Clear()
        {
            lock (_lock)
            {
                _history.Clear();
            }
        }
    }
}

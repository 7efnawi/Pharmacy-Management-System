using System;
using System.Collections.Generic;

namespace PharmacyApp.Domain.Repositories
{
    internal static class IdSequenceHelper
    {
        /// <summary>
        /// Computes the next safe monotonic integer suffix greater than any existing prefixed ID.
        /// </summary>
        internal static int NextSequenceAfter(IEnumerable<string> existingIds, string prefix)
        {
            int max = 0;
            foreach (var id in existingIds)
            {
                if (!string.IsNullOrEmpty(id) &&
                    id.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(id.AsSpan(prefix.Length), out int seq) &&
                    seq > max)
                {
                    max = seq;
                }
            }
            return max + 1;
        }
    }
}

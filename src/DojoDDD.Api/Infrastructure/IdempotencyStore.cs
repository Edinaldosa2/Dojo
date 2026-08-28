using System;
using System.Collections.Concurrent;

namespace DojoDDD.Api.Infrastructure
{
    public class IdempotencyStore
    {
        private readonly ConcurrentDictionary<string, string> _chaves =
            new ConcurrentDictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        public bool TryGet(string key, out string ordemId)
        {
            ordemId = null;
            if (string.IsNullOrWhiteSpace(key))
                return false;

            return _chaves.TryGetValue(key.Trim(), out ordemId);
        }

        public void Remember(string key, string ordemId)
        {
            if (string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(ordemId))
                return;

            _chaves[key.Trim()] = ordemId;
        }
    }
}

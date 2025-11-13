using System;

namespace dictionery_Tkey_Tvalue;


public class KeyStorage<TKey, TValue>
{
    private Dictionary<TKey, TValue> storage = new Dictionary<TKey, TValue>();
    public void Add(TKey key, TValue value)
    {
        storage[key] = value;
    }
    public TValue Get(TKey key)
    {
        return storage[key];
    }
    public bool ContainsKey(TKey key)
    {
        return storage.ContainsKey(key);
    }
    public void Remove(TKey key)
    {
        storage.Remove(key);
    }
    public IEnumerable<TKey> GetAllKeys()
    {
        return storage.Keys;
    }
    public IEnumerable<TValue> GetValues()
    {
        return storage.Values;
    }
}

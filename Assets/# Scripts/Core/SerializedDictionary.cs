using UnityEngine;
using System.Collections.Generic;
using System;
using Core;

[Serializable]
public class SerializedDictionary<TKey, TValue>
{
    [SerializeField] private Core.KeyValuePair<TKey, TValue>[] elements;
    private Dictionary<TKey, TValue> _elementsDic = new Dictionary<TKey, TValue>();

    public SerializedDictionary()
    {
        if (elements is not null) foreach (var element in elements)
        {
            _elementsDic.Add(element.Key, element.Value);
        }
    }

    public void Add(TKey key, TValue value)
    {
        _elementsDic.Add(key, value);
    }

    public void Remove(TKey key)
    {
        _elementsDic.Remove(key);
    }

    public TValue this[TKey key] => _elementsDic[key];
}
using UnityEngine;
using System.Collections.Generic;
using System;
using Core;

[Serializable]
public class SerializedDictionary<TKey, TValue>
{
    [SerializeField] private List<Core.KeyValuePair<TKey, TValue>> _elements;
    public int Count => _elements.Count;
    // public Core.KeyValuePair<TKey, TValue>[] Elements
    // {
    //     get { return _elements; }
    //     set
    //     {
    //         _elements = value;

    //     }
    // }
    // private Dictionary<TKey, TValue> _elementsDic = new Dictionary<TKey, TValue>();

    // private void Initialize()
    // {
    //     foreach (var element in _elements)
    //     {
    //         _elementsDic.Add(element.Key, element.Value);
    //     }
    // }
    public bool ContainsKey(TKey key) {
        foreach (var element in _elements) if (EqualityComparer<TKey>.Default.Equals(element.Key, key)) return true;
        return false;
    }
    public void Add(TKey key, TValue value)
    {
        if (!ContainsKey(key)) _elements.Add(new Core.KeyValuePair<TKey, TValue>(key, value));
    }

    public void Remove(TKey key)
    {
        if (ContainsKey(key))
        {
            foreach (var element in _elements) if (EqualityComparer<TKey>.Default.Equals(element.Key, key)) _elements.Remove(element);
        }
        
    }

    

    public TValue this[TKey key]
    {
        get
        {
            if (ContainsKey(key)) foreach (var element in _elements) if (EqualityComparer<TKey>.Default.Equals(element.Key, key)) return element.Value;
            return default(TValue);
        }
    }
}
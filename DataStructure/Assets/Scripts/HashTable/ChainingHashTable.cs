using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using UnityEngine.InputSystem;
using static UnityEditor.Progress;

public class ChainingHashTable<TKey, TValue> : IDictionary<TKey, TValue>
{
    private const int HASH_SIZE = 16;
    private const float LoadFactor = 0.7f;

    private LinkedList<KeyValuePair<TKey, TValue>>[] table;
    private bool[] occupied;
    private int size;
    private int count;

    public TValue this[TKey key] 
    { 
        get
        {
            if (key == null) throw new ArgumentException();
            int index = GetPrimaryHashCode(key);

            if (occupied[index])
            {
                var data = FindKeyToPair(key);
                return data.Value;
            }
            else
            {
                throw new ArgumentException();
            }
        } 
        set
        {
            if (key == null) throw new ArgumentException();
            int index = GetPrimaryHashCode(key);

            if (occupied[index])
            {
                var data = FindKeyToPair(key);
                var node = table[index].Find(data);
                node.Value = new KeyValuePair<TKey , TValue>(key , value);
            }
            else
            {
                throw new ArgumentException();
            }
        } 
    }
    public ICollection<TKey> Keys => Enumerable.Range(0, size)
        .Where(i => occupied[i])
        .SelectMany(i => table[i])
        .Select(i => i.Key)
        .ToList();
    public ICollection<TValue> Values => Enumerable.Range(0, size)
        .Where(i => occupied[i])
        .SelectMany(i => table[i])
        .Select(i => i.Value)
        .ToList();
    public int Count => size;
    public bool IsReadOnly => false;

    public ChainingHashTable()
    {
        table = new LinkedList<KeyValuePair<TKey, TValue>>[HASH_SIZE];
        occupied = new bool[HASH_SIZE];
        size = HASH_SIZE;
        count = 0;
    }

    public void Add(TKey key, TValue value)
    {
        int index = GetPrimaryHashCode(key);

        if (table[index] == null)
        {
            table[index] = new LinkedList<KeyValuePair<TKey, TValue>>();
        }

        table[index].AddLast(new KeyValuePair<TKey , TValue>(key , value));
        occupied[index] = true;
        count++;

        if((double)count / size >= LoadFactor)
        {
            Resize();
        }
    }

    public void Add(KeyValuePair<TKey, TValue> item)
    {
        Add(item.Key, item.Value);
    }

    public void Clear()
    {
        Array.Clear(table, 0, size);
        Array.Clear(occupied, 0, size);
        count = 0;
    }

    public bool Contains(KeyValuePair<TKey, TValue> item)
    {
        if(!ContainsKey(item.Key))
        {
            return false;
        }

        int index = GetPrimaryHashCode(item.Key);
        return table[index].Find(item) != null;
    }

    public bool ContainsKey(TKey key)
    {
        int index = GetPrimaryHashCode(key);
        return occupied[index];
    }

    public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
    {
        int index = arrayIndex;

        foreach(var data in this)
        {
            array[index++] = data;
        }
    }

    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
    {
        for(int i = 0; i < table.Length; i++)
        {
            if (occupied[i])
            {
                var node = table[i].First;
                while(node != null)
                {
                    yield return node.Value;
                    node = node.Next;
                }
            }
        }
    }

    public bool Remove(TKey key)
    {
        var data = FindKeyToPair(key);
        if(!data.Key.Equals(default(TKey)) && !data.Value.Equals(default(TValue)))
        {
            return Remove(data);
        }

        return false;
    }

    public bool Remove(KeyValuePair<TKey, TValue> item)
    {
        int index = GetPrimaryHashCode(item.Key);

        if (occupied[index])
        {
            table[index].Remove(item);
            if (table[index].Count == 0) 
                occupied[index] = false;

            count--;
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool TryGetValue(TKey key, out TValue value)
    {
        throw new System.NotImplementedException();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private int GetPrimaryHashCode(TKey key)
    {
        if (key == null) throw new ArgumentException();

        int hash = key.GetHashCode();
        return hash % size;
    }

    private KeyValuePair<TKey , TValue> FindKeyToPair(TKey key)
    {
        if (key == null) throw new ArgumentNullException();

        int index = GetPrimaryHashCode(key);
        if (!occupied[index]) throw new ArgumentException();

        KeyValuePair<TKey, TValue> pair = new KeyValuePair<TKey, TValue>(default(TKey) , default(TValue));
        var linkedList = table[index];

        foreach(var datas in linkedList)
        {
            if(datas.Key.Equals(key))
            {
                pair = datas;
                return pair;
            }
        }

        return pair;
    }

    public int GetSize()
    {
        return size;
    }

    private void Resize()
    {
        int newSize = size * 2;

        int pSize = size;
        var pTable = table;
        var pOccupied = occupied;

        pTable = new LinkedList<KeyValuePair<TKey, TValue>>[newSize];
        pOccupied = new bool[newSize];

        for(int i = 0; i < pSize; i++)
        {
            table[i] = pTable[i];
            occupied[i] = pOccupied[i];
        }
    }

    public LinkedList<KeyValuePair<TKey , TValue>> FindIndex(int index)
    {
        return table[index];
    }
}

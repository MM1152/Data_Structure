using NUnit.Framework.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.Progress;
public class BinarySearchTree<TKey, TValue> : IDictionary<TKey, TValue> where TKey : IComparable<TKey>
{
    public TreeNode<TKey, TValue> root;

    public BinarySearchTree()
    {
        root = null;
    }

    public TValue this[TKey key] 
    {
        get
        {
            if(TryGetValue(root , key , out TValue value))
            {
                return value;
            }
            else
            {
                throw new KeyNotFoundException($"키 {key}에 해당하는 키가 존재하지 않습니다.");
            }
        }
        set
        {
            root = AddOrUpdate(root, key, value);
        }
    }

    protected virtual TreeNode<TKey, TValue> AddOrUpdate(TreeNode<TKey , TValue> node, TKey key , TValue value)
    {
        if(node == null)
        {
            return new TreeNode<TKey, TValue>(key , value);
        }

        int compare = key.CompareTo(node.Key);

        if(compare < 0)
        {
            node.Left = AddOrUpdate(node.Left , key , value);
        }
        else if(compare > 0)
        {
            node.Right = AddOrUpdate(node.Right, key , value);
        }
        else
        {
            node.Value = value;
        }
        UpdateHeight(node);
        return node;
    }

    public ICollection<TKey> Keys => InOrderTraverasl().Select(kvp => kvp.Key).ToList();
    public ICollection<TValue> Values => InOrderTraverasl().Select(kvp => kvp.Value).ToList();

    public int Count => CountNodes(root);
    protected virtual int CountNodes(TreeNode<TKey ,TValue> node)
    {
        if(node == null)
        {
            return 0;
        }

        return 1 + CountNodes(node.Left) + CountNodes(node.Right);
    }
    public bool IsReadOnly => false;

    public void Add(TKey key, TValue value)
    {
        root = Add(root, key, value);
    }

    public void Add(KeyValuePair<TKey, TValue> item)
    {
        Add(item.Key, item.Value);
    }

    protected virtual TreeNode<TKey, TValue> Add(TreeNode<TKey, TValue> node , TKey key , TValue value)
    {
        if(node == null)
        {
            return new TreeNode<TKey, TValue>(key , value);
        }

        int compare = key.CompareTo(node.Key);
        if (compare < 0)
        {
            node.Left = Add(node.Left, key, value);
        }
        else if (compare > 0)
        {
            node.Right = Add(node.Right, key, value);
        }
        else
        {
            throw new ArgumentException($"키 {key}는 이미 존재합니다.");
        }
        UpdateHeight(node);
        return node;
    }

    public void Clear()
    {
        root = null;
    }

    public bool Contains(KeyValuePair<TKey, TValue> item)
    {
        return ContainsKey(item.Key);
    }

    public bool ContainsKey(TKey key)
    {
        return TryGetValue(key, out _);
    }

    public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
    {
        foreach (var item in array)
        {
            array[arrayIndex++] = item;
        }    
    }

    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
    {
        return InOrderTraverasl().GetEnumerator();
    }
    
    protected virtual TreeNode<TKey , TValue> Remove(TreeNode<TKey , TValue> node , TKey key)
    {
        if(node == null)
        {
            return node;
        }

        int compare = key.CompareTo(node.Key);
        if(compare < 0)
        {
            node.Left = Remove(node.Left, key);
        }
        else if(compare > 0)
        {
            node.Right = Remove(node.Right, key);
        }
        else
        {
            if(node.Left == null)
            {
                return node.Right;
            }
            else if(node.Right == null)
            {
                return node.Left;
            }

            TreeNode<TKey, TValue> minNode = FindMin(node.Right);

            node.Key = minNode.Key;
            node.Value = minNode.Value;

            node.Right = Remove(node.Right, minNode.Key);
        }
        UpdateHeight(node);
        return node;
    }

    public bool Remove(TKey key)
    {
        int initalCount = Count;
        root = Remove(root, key);
        return Count < initalCount;
    }

    public bool Remove(KeyValuePair<TKey, TValue> item)
    {
        return Remove(item.Key);
    }

    protected virtual TreeNode<TKey , TValue> FindMin(TreeNode<TKey , TValue> node)
    {
        while(node.Left != null)
        {
            node = node.Left;
        }

        return node;
    }

    public bool TryGetValue(TKey key, out TValue value)
    {
        return TryGetValue(root, key, out value);
    }

    protected bool TryGetValue(TreeNode<TKey, TValue> node, TKey key, out TValue value)
    {
        if(node == null)
        {
            value = default(TValue);
            return false;
        }

        int compare = key.CompareTo(node.Key);
        if(compare == 0)
        {
            value = node.Value;
            return true;
        }
        else if(compare < 1)
        {
            return TryGetValue(node.Left, key, out value);
        }
        else
        {
            return TryGetValue(node.Right, key, out value);
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public virtual IEnumerable<KeyValuePair<TKey , TValue>> InOrderTraverasl()
    {
        return InOrderTraverasl(root);
    }

    public virtual IEnumerable<KeyValuePair<TKey, TValue>> InOrderTraverasl(TreeNode<TKey , TValue> node)
    {
        if(node != null)
        {
            foreach (var kvp in InOrderTraverasl(node.Left))
            {
                yield return kvp;
            }
            yield return new KeyValuePair<TKey, TValue>(node.Key, node.Value);
            foreach (var kvp in InOrderTraverasl(node.Right))
            {
                yield return kvp;
            }
        }
    }
    protected virtual IEnumerable<KeyValuePair<TKey, TValue>> PreOrderTraverasl(TreeNode<TKey, TValue> node)
    {
        if (node != null)
        {
            yield return new KeyValuePair<TKey, TValue>(node.Key, node.Value);
            foreach (var kvp in PreOrderTraverasl(node.Left))
            {
                yield return kvp;
            }
            foreach (var kvp in PreOrderTraverasl(node.Right))
            {
                yield return kvp;
            }
        }
    }
    public virtual IEnumerable<KeyValuePair<TKey, TValue>> PreOrderTraverasl()
    {
        return PreOrderTraverasl(root);
    }

    public virtual IEnumerable<KeyValuePair<TKey, TValue>> PostOrderTraverasl(TreeNode<TKey, TValue> node)
    {
        if (node != null)
        {
            foreach (var kvp in PreOrderTraverasl(node.Left))
            {
                yield return kvp;
            }
            foreach (var kvp in PreOrderTraverasl(node.Right))
            {
                yield return kvp;
            }
            yield return new KeyValuePair<TKey, TValue>(node.Key, node.Value);
        }
    }
    public virtual IEnumerable<KeyValuePair<TKey, TValue>> PostOrderTraverasl()
    {
        return PostOrderTraverasl(root);
    }

    public virtual IEnumerable<KeyValuePair<TKey, TValue>> LevelOrderTraverasl(TreeNode<TKey, TValue> node)
    {
        Queue<TreeNode<TKey, TValue>> queue = new Queue<TreeNode<TKey, TValue>>();
        queue.Enqueue(node);

        while(queue.Count != 0)
        {
            var curTreeNode = queue.Dequeue();   
            if(curTreeNode.Left != null)
            {
                queue.Enqueue(curTreeNode.Left);
            }
            if (curTreeNode.Right != null)
            {
                queue.Enqueue(curTreeNode.Right);
            }

            yield return new KeyValuePair<TKey , TValue>(curTreeNode.Key , curTreeNode.Value);
        }
    }
    public virtual IEnumerable<KeyValuePair<TKey, TValue>> LevelOrderTraverasl()
    {
        return LevelOrderTraverasl(root);
    }

    protected virtual void UpdateHeight(TreeNode<TKey, TValue> node)
    {
        node.Height = Mathf.Max(Height(node.Left) , Height(node.Right)) + 1;
    }

    protected virtual int Height(TreeNode<TKey , TValue> node)
    {
        return node == null ? 0 : node.Height;
    }
}
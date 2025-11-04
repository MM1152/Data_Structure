using System.Collections;
using UnityEngine;

public class BinaryTreeTest : MonoBehaviour
{
    public BinaryTreeVisualizer treeVisualizer;

    [SerializeField] private int nodeCount = 10;
    [SerializeField] private int minKey = 1;
    [SerializeField] private int maxKey = 1000;

    private VisualizableBST<int, string> tree;
    private Coroutine co;
    private void Start()    
    {
        GenerateRandomTree();
    }

    public void GenerateRandomTree()
    {
        tree = new VisualizableBST<int, string>();
        int addedNodes = 0;
        while (addedNodes < nodeCount)
        {
            int key = Random.Range(minKey, maxKey + 1);

            if (!tree.ContainsKey(key))
            {
                string value = $"V-{key}";
                tree.Add(key, value);
                addedNodes++;
            }
        }

        treeVisualizer.VisualizeTree(tree);
    }

    public void RemoveRandom()
    {
        float rand = Random.Range(0f, 1f);
        var removeTree = tree.GetRoot();
        while(rand < 0.5f) 
        {
            if(removeTree.Left == null && removeTree.Right == null)
            {
                break;
            }

            if(removeTree.Left != null)
            {
                removeTree = removeTree.Left;
            }else
            {
                removeTree = removeTree.Right;
            }
        }

        tree.Remove(removeTree.Key);
    }

    [ContextMenu("Generate New Random Tree")]
    public void RegenerateTree()
    {
        GenerateRandomTree();
    }

    [ContextMenu("Remove RandomTree")]
    public void RemoveRandomTree()
    {
        RemoveRandom();
        treeVisualizer.VisualizeTree(tree);
    }

    [ContextMenu("Add New RandomTree")]
    public void AddRandomTree()
    {
        int key = Random.Range(minKey, maxKey + 1);
        string value = $"V-{key}";
        tree.Add(key, value);

        treeVisualizer.VisualizeTree(tree);
    }

    [ContextMenu("Traversing the tree")]
    public void Traversing()
    {
        if(co == null)
        {
            co = StartCoroutine(ShowCo());
        }
    }

    private IEnumerator ShowCo()
    {
        foreach (var node in tree.InOrderTraverasl())
        {
            Debug.Log(node.Key);
            yield return new WaitForSeconds(1f);
        }
        co = null;
    }
}
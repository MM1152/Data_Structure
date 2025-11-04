using System.Collections.Generic;
using UnityEngine;
using static GraphTest;

public class GraphTest : MonoBehaviour
{
    public enum Algorithm
    {
        DFS,
        BFS,
        DFSReclusive,
        BFSPathFind,
        Dikjstra,
        AStar,
    }
    public Algorithm algorithm;
    public UIGraphNode nodePrefab;
    public List<UIGraphNode> uiNodes = new List<UIGraphNode>();
    public Transform uiNodeRoot;

    private Graph graph;

    private void Start()
    {
        int[,] nodes =
        {
            { 1,-1,1,1,1 },
            { 1,-1,1,1,1 },
            { 1,-1,1,1,1 },
            { 1,-1,1,1,1 },
            { 1,1,1,1,1 },
        };
        graph = new Graph();
        graph.Init(nodes);
        InitUiNodes(graph);
    }

    public int startIndex;
    public int endIndex;
    
    [ContextMenu("Search")]
    public void Search()
    {
        GraphSearch graphSearch = new GraphSearch();
        graphSearch.Init(graph);
        switch (algorithm)
        {
            case Algorithm.DFS:
                graphSearch.DFS(graph.nodes[startIndex]);
                break;
            case Algorithm.BFS:
                graphSearch.BFS(graph.nodes[startIndex]);
                break;
            case Algorithm.DFSReclusive:
                graphSearch.DFSRecursive(graph.nodes[startIndex]);
                break;
            case Algorithm.BFSPathFind:
                graphSearch.BFSPathFind(graph.nodes[startIndex] , graph.nodes[endIndex]);
                break;
            case Algorithm.Dikjstra:
                graphSearch.Dikjstra(graph.nodes[startIndex], graph.nodes[endIndex]);
                break;
            case Algorithm.AStar:
                graphSearch.AStar(graph.nodes[startIndex], graph.nodes[endIndex]);
                break;
        }
        ResetUiNode();

        for(int i = 0; i < graphSearch.path.Count; i++)
        {
            var node = graphSearch.path[i];
            var color = Color.Lerp(Color.red, Color.green, (float)i / (graphSearch.path.Count - 1));
            uiNodes[node.id].SetColor(color);
            uiNodes[node.id].SetText($"ID: {node.id}\nWeight: {node.weight}\nPath: {i}");
        }
    }
    private void InitUiNodes(Graph graph)
    {
        foreach (var node in graph.nodes)
        {
            var uiNode = Instantiate(nodePrefab , uiNodeRoot);
            uiNode.SetNode(node);
            uiNode.Reset();
            uiNodes.Add(uiNode);
        }
    }

    private void ResetUiNode()
    {
        foreach(var node in uiNodes)
        {
            node.Reset();
        }
    }
}

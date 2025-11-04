using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;

public class GraphSearch
{
    private Graph graph;
    public List<GraphNode> path = new List<GraphNode>();

    public void Init(Graph graph)
    {
        this.graph = graph;
    }

    public void DFS(GraphNode node) 
    {
        path.Clear();
        
        var visited = new HashSet<GraphNode>();
        var stack = new Stack<GraphNode>();

        stack.Push(node);

        while(stack.Count > 0)
        {
            var currentNode = stack.Pop();
            path.Add(currentNode);
            visited.Add(currentNode);
            foreach(var adjcent in currentNode.adjacents)
            {
                if (!adjcent.CanVisit || visited.Contains(adjcent) || stack.Contains(adjcent)) continue;
               
                stack.Push(adjcent);
            }
        }
    }

    public void BFSPathFind(GraphNode startNode , GraphNode endNode)
    {
        path.Clear();
        var visited = new HashSet<GraphNode>();
        Queue<GraphNode> queue = new Queue<GraphNode>();
        queue.Enqueue(startNode);
        
        while(queue.Count > 0)
        {
            var currentNode = queue.Dequeue();
            if(currentNode == endNode)
            {
                break;
            }
            visited.Add(currentNode);
            
            foreach(var adjcent in currentNode.adjacents)
            {
                if (!adjcent.CanVisit || visited.Contains(adjcent) || queue.Contains(adjcent)) continue;
                adjcent.previous = currentNode;
                queue.Enqueue(adjcent);
            }
        }

        var curNode = endNode;
        while(curNode != null)
        {
            path.Add(curNode);
            curNode = curNode.previous;
        }
        path.Reverse();
    }

    public void DFSRecursive(GraphNode node)
    {
        path.Clear();
        var visited = new HashSet<GraphNode>();
        DFSRecursive(node, visited);
    }
        
    protected void DFSRecursive(GraphNode node , HashSet<GraphNode> visited)
    {
        if (visited.Contains(node)) return;

        visited.Add(node);
        path.Add(node);
        foreach(var newNode in node.adjacents)
        {
            DFSRecursive(newNode , visited);
        }
    }

    public void BFS(GraphNode node)
    {
        path.Clear();

        var visited = new HashSet<GraphNode>();
        var queue = new Queue<GraphNode>();

        queue.Enqueue(node);

        while (queue.Count > 0)
        {
            var currentNode = queue.Dequeue();
            path.Add(currentNode);
            visited.Add(currentNode);
            foreach (var adjcent in currentNode.adjacents)
            {
                if (!adjcent.CanVisit || visited.Contains(adjcent) || queue.Contains(adjcent)) continue;

                queue.Enqueue(adjcent);
            }
        }
    }

    public bool Dikjstra(GraphNode start , GraphNode goal)
    {
        path.Clear();
        graph.ResetNodePrevious();

        var visited = new HashSet<GraphNode>();
        var pQueue = new PriorityQueue<GraphNode, int>();

        var distances = new int[graph.nodes.Length];
        for(int i = 0; i < distances.Length; i++)
        {
            distances[i] = int.MaxValue;
        }

        distances[start.id] = start.weight;
        pQueue.Enqueue(start , distances[start.id]);

        bool success = false;
        while(pQueue.Count > 0)
        {
            var currentNode = pQueue.Dequeue();
            if (visited.Contains(currentNode))
            {
                continue;
            }
            if(currentNode == goal)
            {
                success = true;
                break;
            }

            visited.Add(currentNode);
            foreach (var adjacent in currentNode.adjacents) 
            {
                if(!adjacent.CanVisit || visited.Contains(adjacent))
                {
                    continue;
                }
                var newDistance = adjacent.weight + distances[currentNode.id];

                if(newDistance < distances[adjacent.id])
                {
                    distances[adjacent.id] = newDistance;
                    adjacent.previous = currentNode;
                    pQueue.Enqueue(adjacent, newDistance);
                }
            }
        }
        if(!success)
        {
            return false;
        }

        GraphNode step = goal;
        while (step != null)
        {
            path.Add(step);
            step = step.previous;
        }

        return true;
    }

    protected int Huristic(GraphNode a , GraphNode b)
    {
        int ax = a.id % graph.cols;
        int ay = a.id / graph.cols;

        int bx = b.id % graph.cols;
        int by = b.id / graph.cols;

        return Mathf.Abs(ax - bx) + Mathf.Abs(ay - by);
    }
    
    public bool AStar(GraphNode start, GraphNode goal)
    {
        path.Clear();
        graph.ResetNodePrevious();

        var visited = new HashSet<GraphNode>();
        var pQueue = new PriorityQueue<GraphNode, int>();

        var distances = new int[graph.nodes.Length];
        var scores = new int[graph.nodes.Length];
        for (int i = 0; i < distances.Length; i++)
        {
            scores[i] = int.MaxValue;
            distances[i] = int.MaxValue;
        }

        distances[start.id] = start.weight;
        scores[start.id] = distances[start.id] + Huristic(start, goal);
        pQueue.Enqueue(start, scores[start.id]);

        bool success = false;
        
        while(pQueue.Count > 0)
        {
            var current = pQueue.Dequeue();

            if (visited.Contains(current)) continue;
            if (current == goal)
            {
                success = true;
                break;
            }
            visited.Add(current);
            foreach (var adjacent in current.adjacents)
            {
                if (!adjacent.CanVisit || visited.Contains(adjacent)) continue;

                var newDistance = distances[adjacent.id] + adjacent.weight;
                if (newDistance < distances[adjacent.id])
                {
                    distances[adjacent.id] = newDistance;
                    scores[adjacent.id] = distances[adjacent.id] + Huristic(adjacent, goal);
                    adjacent.previous = current;

                    pQueue.Enqueue(adjacent, scores[adjacent.id]);
                }
            }
        }

        if (!success)
        {
            return false;
        }

        GraphNode step = goal;
        while (step != null)
        {
            path.Add(step);
            step = step.previous;
        }

        return true;
    }

}


using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;

public class TilePathFind
{
    public List<Tile> path = new List<Tile>();
    private Stage stage;
    private Map map;
    public void Init(Stage stage)
    {
        this.stage = stage;
        this.map = stage.Map;
    }

    private int Huristic(Vector3 pos1 , Vector3 pos2)
    {
        return Mathf.RoundToInt(Mathf.Abs(pos2.x - pos1.x) + Mathf.Abs(pos2.y - pos1.y));
    }

    public bool AStar(Tile start, Tile goal)
    {
        path.Clear();
        stage.ResetTilePrivious();

        var visited = new HashSet<Tile>();
        var pQueue = new PriorityQueue<Tile, int>();

        var distances = new int[map.tiles.Length];
        var scores = new int[map.tiles.Length];
        for (int i = 0; i < distances.Length; i++)
        {
            scores[i] = int.MaxValue;
            distances[i] = int.MaxValue;
        }

        distances[start.id] = start.Weight;
        scores[start.id] 
            = distances[start.id] + Huristic(stage.GetTilePos(start.id) , stage.GetTilePos(goal.id));
        pQueue.Enqueue(start, scores[start.id]);

        bool success = false;

        while (pQueue.Count > 0)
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
                if (adjacent == null) continue;
                if (!adjacent.CanMove || visited.Contains(adjacent)) continue;
                
                var newDistance = distances[adjacent.id] + adjacent.Weight;
                if (newDistance < distances[adjacent.id])
                {
                    distances[adjacent.id] = newDistance;
                    scores[adjacent.id] = distances[adjacent.id] + Huristic(stage.GetTilePos(adjacent.id), stage.GetTilePos(goal.id));
                    adjacent.previous = current;
                    pQueue.Enqueue(adjacent, scores[adjacent.id]);
                }
            }
        }

        if (!success)
        {
            return false;
        }

        Tile step = goal;
        while (step != null)
        {
            path.Add(step);
            step = step.previous;
        }
        path.Reverse();
        return true;    
    }
}
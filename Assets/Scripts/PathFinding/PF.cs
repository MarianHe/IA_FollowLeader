using System.Collections.Generic;
using UnityEngine;

public class PF : MonoBehaviour
{
    public List<Pf_Node> ConstructBFS(Pf_Node startingNode, Pf_Node goalNode)
    {
        if (!startingNode || !goalNode) return null;

        Queue<Pf_Node> frontier = new();
        frontier.Enqueue(startingNode);//Enqueue = Add

        Dictionary<Pf_Node, Pf_Node> cameFrom = new();
        cameFrom.Add(startingNode, null);

        while (frontier.Count > 0)
        {
            Pf_Node current = frontier.Dequeue();//Get + Remove

            if (current == goalNode)
            {
                List<Pf_Node> path = new();
                Pf_Node nodeToAdd = current;

                while (nodeToAdd != null)
                {
                    path.Add(nodeToAdd);
                    nodeToAdd = cameFrom[nodeToAdd];
                }
                path.Reverse();
                return path;
            }

            foreach (Pf_Node next in current.GetNeighbors())
            {
                if (!cameFrom.ContainsKey(next))
                {
                    frontier.Enqueue(next);
                    cameFrom.Add(next, current);
                }
            }
        }

        return null;
    }

    public List<Pf_Node> GreedyBFS(Pf_Node startingNode, Pf_Node goalNode)
    {
        if (!startingNode || !goalNode) return null;

        PriorityQueue frontier = new();
        frontier.Put(startingNode, startingNode.cost);//Enqueue = Add

        Dictionary<Pf_Node, Pf_Node> cameFrom = new();
        cameFrom.Add(startingNode, null);



        while (frontier.Count > 0)
        {
            Pf_Node current = frontier.Get();//Get + Remove

            if (current == goalNode)
            {
                List<Pf_Node> path = new();
                Pf_Node nodeToAdd = current;

                while (nodeToAdd != null)
                {
                    path.Add(nodeToAdd);
                    nodeToAdd = cameFrom[nodeToAdd];
                }
                path.Reverse();
                return path;
            }

            foreach (Pf_Node next in current.GetNeighbors())
            {
                if (!cameFrom.ContainsKey(next))
                {
                    frontier.Put(next, next.cost);
                    cameFrom.Add(next, current);
                }
            }
        }

        return null;
    }

    public List<Pf_Node> ConstructDijkstra(Pf_Node startingNode, Pf_Node goalNode)
    {
        if (!startingNode || !goalNode) return null;

        PriorityQueue frontier = new();
        frontier.Put(startingNode, startingNode.cost);//Enqueue = Add

        Dictionary<Pf_Node, Pf_Node> cameFrom = new();
        cameFrom.Add(startingNode, null);

        Dictionary<Pf_Node, float> costSoFar = new();
        costSoFar.Add(startingNode, startingNode.cost);//corregir de la clase anterior

        while (frontier.Count > 0)
        {
            Pf_Node current = frontier.Get();//Get + Remove

            if (current == goalNode)
            {
                List<Pf_Node> path = new();
                Pf_Node nodeToAdd = current;

                while (nodeToAdd != null)
                {
                    path.Add(nodeToAdd);
                    nodeToAdd = cameFrom[nodeToAdd];
                }
                path.Reverse();
                return path;
            }

            foreach (Pf_Node next in current.GetNeighbors())
            {
                float newCost = costSoFar[current] + next.cost;

                if (!cameFrom.ContainsKey(next))
                {
                    frontier.Put(next, next.cost);
                    cameFrom.Add(next, current);
                    costSoFar.Add(next, newCost);
                }
            }
        }

        return null;
    }

    public List<Pf_Node> ConstructPathAStar(Pf_Node startingNode, Pf_Node goalNode)
    {
        if (!startingNode || !goalNode) return null;

        PriorityQueue frontier = new();
        frontier.Put(startingNode, startingNode.cost);//Enqueue = Add

        Dictionary<Pf_Node, Pf_Node> cameFrom = new();
        cameFrom.Add(startingNode, null);

        Dictionary<Pf_Node, float> costSoFar = new();
        costSoFar.Add(startingNode, startingNode.cost);

        while (frontier.Count > 0)
        {
            Pf_Node current = frontier.Get();//Get + Remove

            if (current == goalNode)
            {
                List<Pf_Node> path = new();
                Pf_Node nodeToAdd = current;

                while (nodeToAdd != null)
                {
                    path.Add(nodeToAdd);
                    nodeToAdd = cameFrom[nodeToAdd];
                }
                path.Reverse();
                return path;
            }

            foreach (Pf_Node next in current.GetNeighbors())
            {
                float dist = Vector3.Distance(goalNode.transform.position, next.transform.position);

                float newCost = costSoFar[current] + dist;
                float priority = newCost + dist;
                if (!cameFrom.ContainsKey(next))
                {
                    frontier.Put(next, priority);
                    cameFrom.Add(next, current);
                    costSoFar.Add(next, newCost);
                }
                else if (newCost < costSoFar[next])
                {
                    frontier.Put(next, priority);
                    cameFrom[next] = current;
                    costSoFar[next] = newCost;
                }
            }
        }

        return null;
    }

    public List<Pf_Node> CosntructThetaStar(Pf_Node startingNode, Pf_Node goalNode, LayerMask obstacleLayer)
    {
        List<Pf_Node> listNodes = ConstructPathAStar(startingNode, goalNode);

        int current = 0;

        while (current + 2 < listNodes.Count)
        {
            if (LineOfSight(listNodes[current].transform.position, listNodes[current + 2].transform.position, obstacleLayer))
            {
                listNodes.RemoveAt(current + 1);
            }
            else
                current++;
        }

        return listNodes;
    }

    private bool LineOfSight(Vector3 start, Vector3 end, LayerMask obstacleLayer)
    {
        Vector3 dir = end - start;
        return !Physics.Raycast(start, dir, dir.magnitude, obstacleLayer);
    }

    private float ManhattanHeuristic(Vector3 a, Vector3 b)
    {
        return Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y);
    }
}

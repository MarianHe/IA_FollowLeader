using System.Collections.Generic;
using UnityEngine;

public class Pf_Node : MonoBehaviour
{
    [Header("Values")]
    public float cost = 0;
    [SerializeField] private float _nodeDistance = 10;
    public float neighborRadius = 1.5f;

    [Header("Lists")]
    [SerializeField] private List<Pf_Node> _saveNeighbors = new();
    [SerializeField] private List<Pf_Node> _neighbors = new();

    [Header("Layers")]
    public LayerMask detectionMask;

    private void Update()
    {
        AddNeighbors(this);
    }

    public void AddNeighbors(Pf_Node vecino)
    {
        List<Pf_Node> detectedNeighbors = new List<Pf_Node>();

        if (Physics.Raycast(transform.position, transform.right, out RaycastHit node, _nodeDistance, detectionMask))
        {
            Pf_Node neighborNode = node.transform.GetComponent<Pf_Node>();
            if (neighborNode != null)
            {
                detectedNeighbors.Add(neighborNode);
                if (!_neighbors.Contains(neighborNode))
                {
                    _neighbors.Add(neighborNode);
                }
            }
        }

        if (Physics.Raycast(transform.position, -transform.forward, out RaycastHit node2, _nodeDistance, detectionMask))
        {
            Pf_Node neighborNode = node2.transform.GetComponent<Pf_Node>();
            if (neighborNode != null)
            {
                detectedNeighbors.Add(neighborNode);
                if (!_neighbors.Contains(neighborNode))
                {
                    _neighbors.Add(neighborNode);
                }
            }
        }

        if (Physics.Raycast(transform.position, -transform.right, out RaycastHit node3, _nodeDistance, detectionMask))
        {
            Pf_Node neighborNode = node3.transform.GetComponent<Pf_Node>();
            if (neighborNode != null)
            {
                detectedNeighbors.Add(neighborNode);
                if (!_neighbors.Contains(neighborNode))
                {
                    _neighbors.Add(neighborNode);
                }
            }
        }

        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit node4, _nodeDistance, detectionMask))
        {
            Pf_Node neighborNode = node4.transform.GetComponent<Pf_Node>();
            if (neighborNode != null)
            {
                detectedNeighbors.Add(neighborNode);
                if (!_neighbors.Contains(neighborNode))
                {
                    _neighbors.Add(neighborNode);
                }
            }
        }

        for (int i = _neighbors.Count - 1; i >= 0; i--)
        {
            if (!detectedNeighbors.Contains(_neighbors[i]))
            {
                _neighbors.RemoveAt(i);
            }
        }

        if (VerifyNodeList())
        {
            UpdatePaths();
        }

        _saveNeighbors = new List<Pf_Node>(_neighbors);
    }


    public List<Pf_Node> GetNeighbors()
    {
        return _neighbors;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + transform.right * _nodeDistance);
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * _nodeDistance);
        Gizmos.DrawLine(transform.position, transform.position - transform.right * _nodeDistance);
        Gizmos.DrawLine(transform.position, transform.position - transform.forward * _nodeDistance);
    }

    void UpdatePaths()
    {

        if (GameManager.instance._greenLeader1.fsm.currentState == GameManager.instance._greenLeader1.travelState && GameManager.instance._blueLeader2.fsm.currentState != null)
        {
            if (GameManager.instance._greenLeader1.goalNode != null)
            {
                GameManager.instance.ContructPath(GameManager.instance._greenLeader1.goalNode, GameManager.instance._greenLeader1.leaderMovement);
            }

        }else if (GameManager.instance._greenLeader1.fsm.currentState == GameManager.instance._greenLeader1.escapeState)
        {
            GameManager.instance.ContructPath(GameManager.instance._greenLeader1.safeNode, GameManager.instance._greenLeader1.leaderMovement);
        }

        if (GameManager.instance._blueLeader2.fsm.currentState == GameManager.instance._blueLeader2.travelState && GameManager.instance._blueLeader2.fsm.currentState != null)
        {
            if (GameManager.instance._blueLeader2.goalNode != null)
            {
                GameManager.instance.ContructPath(GameManager.instance._blueLeader2.goalNode, GameManager.instance._blueLeader2.leaderMovement);
            }

        }else if (GameManager.instance._blueLeader2.fsm.currentState == GameManager.instance._blueLeader2.escapeState)
        {
            GameManager.instance.ContructPath(GameManager.instance._blueLeader2.safeNode, GameManager.instance._blueLeader2.leaderMovement);
        }

        _saveNeighbors = new List<Pf_Node>(_neighbors);

    }

    bool VerifyNodeList()
    {

        if (_neighbors.Count != _saveNeighbors.Count)
        {
            return true;
        }

        foreach (var node in _neighbors)
        {
            if (!_saveNeighbors.Contains(node))
            {
                return true;
            }
        }

        return false;
    }
}
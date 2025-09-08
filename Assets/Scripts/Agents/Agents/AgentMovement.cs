using System.Collections.Generic;
using UnityEngine;

public abstract class AgentMovement
{
    [Header("Values")]
    public float _speed = 100f;
    public float _rotationSpeed = 400;

    public float angleToTeamEnemy;
    public float _visionRange = 1000f;
    public float fieldOfView = 100f;
    public float _attackDistance = 0.5f;
    public float _obstacleDetectionRange = 3f;

    [Header("Vector 3")]
    public Vector3 directionToTeamEnemy;

    [Header("Transforms")]
    public Transform _agentTransform;

    [Header("Bools")]
    public bool traveling;

    [Header("Lists")]
    public List<Agent> enemyTeamList = new();
    public List<Pf_Node> _path = new();
    public List<Agent> _enemy = new();

    [Header("Enums")]
    [SerializeField] protected TeamType _myTeam;

    [Header("Nodes")]
    protected Pf_Node _safeNode;
    public Pf_Node _targetNode;

    [Header("Layer Masks")]
    [SerializeField] protected LayerMask _obstacleLayer;
    [SerializeField] protected LayerMask _blockLOSLayer;
    [SerializeField] protected LayerMask _enemyTeamLayer;

    [Header("References")]
    public Agent currentTeamEnemy;
    public Agent _agent;

    public void SetPath(List<Pf_Node> path)
    {
        if (path.Count <= 0) return;
        this._path = path;
    }

    public void FollowPath()
    {
        if (_path.Count <= 0) 
        {
            traveling = false;
            return;
        }

        traveling = true;

        Vector3 dir = _path[0].transform.position - _agentTransform.position;
        dir.y = 0;

        if (dir != Vector3.zero)
        {
            Quaternion goalRotation = Quaternion.LookRotation(dir);
            _agentTransform.rotation = Quaternion.Slerp(_agentTransform.rotation, goalRotation, Time.deltaTime * _rotationSpeed);
        }

        if (dir.magnitude < 0.25f)
            _path.RemoveAt(0);

        _agentTransform.position += dir.normalized * _speed * Time.deltaTime;

    }

    public Pf_Node FindClosestNode()
    {
        Pf_Node closestNode = null;
        float closestDistance = float.MaxValue;
        List<Pf_Node> equallyCloseNodes = new List<Pf_Node>();

        foreach (Pf_Node node in GameManager.instance.nodesList)
        {
            float distance = Vector3.Distance(_agentTransform.position, node.transform.position);
           
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestNode = node.GetComponent<Pf_Node>();
                equallyCloseNodes.Clear();
                equallyCloseNodes.Add(closestNode);
            }
            else if (Mathf.Approximately(distance, closestDistance))
            {
                equallyCloseNodes.Add(node.GetComponent<Pf_Node>());
            }
        }
        return closestNode;
    }

    public Agent FindClosestTeamEnemy()
    {
        if (enemyTeamList == null || enemyTeamList.Count == 0)
        {
            Debug.LogWarning("La lista de enemigos está vacía o no inicializada.");
            return null;
        }

        Agent closestTeamEnemy = null;
        float closestDistance = float.MaxValue;

        foreach (Agent enemy in enemyTeamList)
        {
            if (enemy == null) continue; // Ignorar enemigos nulos

            float distance = Vector3.Distance(_agentTransform.position, enemy.transform.position);

            // Encontrar al enemigo más cercano
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestTeamEnemy = enemy;
            }
        }

        // Si no se encontró un enemigo más cercano, devolver el primero válido
        if (closestTeamEnemy == null)
        {
            closestTeamEnemy = enemyTeamList.Find(e => e != null);
            Debug.LogWarning("No se encontró el enemigo más cercano, devolviendo el primero válido.");
        }

        if (closestTeamEnemy == null)
        {
            Debug.LogError("No se pudo encontrar ningún enemigo válido en la lista.");
        }

        return closestTeamEnemy;
    }

    public bool CheckEnemyTeamVisibility()
    {
        foreach (var enemy in enemyTeamList)
        {

            directionToTeamEnemy = enemy.transform.position - _agentTransform.position;
            angleToTeamEnemy = Vector3.Angle(_agentTransform.forward, directionToTeamEnemy);

            if (angleToTeamEnemy < fieldOfView / 2 && directionToTeamEnemy.magnitude <= _visionRange)
            {
                if (!Physics.Raycast(_agentTransform.position, directionToTeamEnemy.normalized,
                    directionToTeamEnemy.magnitude, _obstacleLayer | _enemyTeamLayer))
                {
                    currentTeamEnemy = FindClosestTeamEnemy();
                    return true;
                }
            }
        }

        return false;
    }

    public void LookAtTarget()
    {
        if (currentTeamEnemy == null)
        {
            Debug.LogWarning("El target no está asignado.");
            return;
        }

        // Dirección hacia el target
        Vector3 direction = (currentTeamEnemy.transform.position - _agentTransform.position).normalized;

        // Rotación hacia el target
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            _agentTransform.rotation = Quaternion.Slerp(_agentTransform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
        }

        // Movimiento hacia el target
        if (Vector3.Distance(_agentTransform.position, currentTeamEnemy.transform.position) > 1f ){
            _agentTransform.position = Vector3.MoveTowards(_agentTransform.position, currentTeamEnemy.transform.position, (_speed * 0.2f) * Time.deltaTime);
        }
        
    }
}

using System.Collections.Generic;
using UnityEngine;

public class FollowersMovement : AgentMovement
{
    [Header ("Values")]
    [SerializeField] protected float _maxSpeed = 4f;
    [SerializeField] protected float _maxScapeSpeed = 4f;
    [SerializeField] protected float _maxForce = 100f;

    [SerializeField] public float _detectionDistance = 2f;
    [SerializeField] private float _turnStrength = 5f;

    [SerializeField, Range(0f, 3f)] float _separattionWeight = 1f;
    [SerializeField, Range(0f, 1f)] float _cohesionWeight = 1f;
    [SerializeField, Range(0f, 1f)] float _alignmentWeight = 1f;

    [SerializeField] float _viewRadius = 5f;
    [SerializeField] float _separationRadius = 1.49f;
    [SerializeField] float _life;
    [SerializeField] float _checkRadius = 5f;

    public int numberOfRays = 17;
    public float angleOfRays = 90f;

    public float angleToLeader;

    [Header("Vector 3")]
    public Vector3 _velocity;
    public Vector3 directionToLeaderEnemy;

    [Header("Bools")]
    public bool isNotHealing = true;

    [Header("Transforms")]
    Transform _leaderTranform;

    FlockManager FM => FlockManager.instance;

    public FollowersMovement(float speed, float rotationSpeed, Transform agentTransform, Agent agent, Transform leaderTranform, LayerMask obstacleLayer, float separattionWeight, float cohesionWeight, float alignmentWeight, float detectionDistance, TeamType myTeam, float visionRange, Pf_Node safeNode, LayerMask enemyTeamLayer, LayerMask blockLOSLayer)
    {
        _speed = speed;
        _maxSpeed = speed;
        _rotationSpeed = rotationSpeed;
        _agentTransform = agentTransform;
        _agent = agent;
        _leaderTranform = leaderTranform;
        _obstacleLayer = obstacleLayer;
        _blockLOSLayer = blockLOSLayer;
        _separattionWeight = separattionWeight;
        _cohesionWeight = cohesionWeight;
        _alignmentWeight = alignmentWeight;
        _detectionDistance = detectionDistance;
        _myTeam = myTeam;
        _visionRange = visionRange;
        _safeNode = safeNode;
        _enemyTeamLayer = enemyTeamLayer;
    }

    public void InitializeFollowersMovement(Followers follower)
    {
        FM.AddBoid(follower);

        if (_myTeam == TeamType.blue)
        {
            enemyTeamList = GameManager.instance.greenTeamList;
        }
        else
        {
            enemyTeamList = GameManager.instance.blueTeamList;
        }
    }

    public void FollowLeaderUpdate()
    {
        Vector3 followLeader = Vector3.zero;
        if (_leaderTranform != null)
        {
            followLeader = Seek(_leaderTranform.position);
        }

        Vector3 maintainDistance = MaintainDistanceWithLeader(_separationRadius);

        Vector3 repelForce = RepelFromLeader(_separationRadius);

        Vector3 combinedForce = followLeader + maintainDistance + repelForce;

        Vector3 combinedForceAdjust = new Vector3(combinedForce.x, 0f, combinedForce.z);

        combinedForceAdjust = ObstacleAvoidance(combinedForce);
        AddForce(combinedForceAdjust);

        _agentTransform.position = FM.GetPositionInBounds(_agentTransform.position);

        Flocking();
        MoveFollowLeader();

    }

    public void UpdateValues()
    {
        _agent._currentTeamEnemy = currentTeamEnemy;
        _agent._enemyTeamList = enemyTeamList;
    }

    void Flocking()
    {
        AddForce(Separation(_separationRadius) * (_separattionWeight * 0.2f));
    }

    protected Vector3 Seek(Vector3 target)
    {
        Vector3 desired = (target - _agentTransform.position).normalized * _maxSpeed;
        return CalculateSteering(desired);
    }

    protected Vector3 CalculateSteering(Vector3 desired)
    {
        Vector3 steering = desired - _velocity;
        return Vector3.ClampMagnitude(steering, _maxForce * Time.deltaTime);
    }

    protected void AddForce(Vector3 force)
        => _velocity = Vector3.ClampMagnitude(_velocity + force, _maxSpeed);

    public void Move()
    {
        if (_velocity.magnitude < 0.01f)
        {
            _velocity = Vector3.zero;
            return;
        }

        _agentTransform.forward = _velocity;
        _agentTransform.position += _velocity * Time.deltaTime;
    }

    public void MoveFollowLeader()
    {
        if (_velocity.magnitude < 0.01f)
        {
            _velocity = Vector3.zero;
            return;
        }

        _agentTransform.LookAt(_leaderTranform);
        _agentTransform.position += _velocity * Time.deltaTime;
    }

    Vector3 Separation(float radius)
    {
        Vector3 desired = Vector3.zero;

        int count = 0;

        foreach (var item in FM.AllFallowers)
        {
            if (item.followerMovement == this) continue;
            Vector3 dir = item.transform.position - _agentTransform.position;
            if (dir.sqrMagnitude > radius * radius) continue;
            count++;
            desired += dir;
        }

        if (count == 0) return desired;
        desired /= count;
        desired *= -1;

        Vector3 desiredAdjust = new Vector3(desired.x, 0f, desired.z);

        return CalculateSteering(desiredAdjust.normalized * _maxSpeed);
    }

    Vector3 MaintainDistanceWithLeader(float desiredDistance)
    {
        if (_leaderTranform == null)
            return Vector3.zero;

        Vector3 direction = _leaderTranform.position - _agentTransform.position;
        float distance = direction.magnitude;

        float tolerance = 0.5f;

        if (distance > desiredDistance - tolerance && distance < desiredDistance + tolerance)
        {
            return -_velocity * 0.5f;
        }

        float factor = Mathf.Clamp01((distance - desiredDistance) / desiredDistance);
        Vector3 desiredVelocity = direction.normalized * _maxSpeed * factor;
        return CalculateSteering(desiredVelocity);
    }

    Vector3 RepelFromLeader(float minDistance)
    {
        if (_leaderTranform == null)
            return Vector3.zero;

        Vector3 direction = _agentTransform.position - _leaderTranform.position;
        float distance = direction.magnitude;

        if (distance < minDistance)
        {
            Vector3 desiredVelocity = direction.normalized * _maxSpeed * (1f - (distance / minDistance));
            Vector3 desiredVelocityAdjusted = new Vector3(desiredVelocity.x, 0f, desiredVelocity.z);
            return CalculateSteering(desiredVelocityAdjusted);
        }

        return Vector3.zero;
    }

    Vector3 Cohesion()
    {
        var desired = Vector3.zero;
        int count = 0;
        foreach (var item in FM.AllFallowers)
        {
            if (item.followerMovement == this) continue;

            if (Vector3.Distance(_agentTransform.position, item.transform.position) > _viewRadius) continue;
            count++;
            desired += item.transform.position;
        }

        if (count == 0) return desired;
        desired /= count;

        return Seek(desired);
    }

    Vector3 Alignment()
    {
        Vector3 desired = Vector3.zero;
        int count = 0;

        foreach (var item in FM.AllFallowers)
        {
            if (item.followerMovement == this) continue;

            if (Vector3.Distance(_agentTransform.position, item.transform.position) > _viewRadius) continue;
            count++;
            desired += item.followerMovement._velocity;
        }

        if (count == 0) return desired;

        return CalculateSteering(desired.normalized * _maxSpeed);
    }

    public bool CheckLeaderTeamVisibility()
    {
        directionToLeaderEnemy = _leaderTranform.position - _agentTransform.position;
        float angleToLeader = Vector3.Angle(_agentTransform.forward, directionToLeaderEnemy);

        if (angleToLeader < fieldOfView && directionToLeaderEnemy.magnitude <= _visionRange)
        {
            Debug.DrawRay(_agentTransform.position, directionToLeaderEnemy.normalized * directionToLeaderEnemy.magnitude, Color.red);

            if (Physics.Raycast(_agentTransform.position, directionToLeaderEnemy.normalized,
                    directionToLeaderEnemy.magnitude, _obstacleLayer))
            {
                Debug.Log("El Raycast choca con un obstáculo.");
                return false;
            }

            Debug.Log("Líder visible");
            return true;
        }

        return true;
    }

    Vector3 ObstacleAvoidance(Vector3 _velocity)
    {
        Vector3[] rayDetectors = {
        _agent.transform.forward,
        -_agent.transform.forward,
        _agent.transform.right,
        -_agent.transform.right
        };

        float pushBackForce = 0.8f;

        for (int i = 0; i < rayDetectors.Length; i++)
        {
            if (Physics.Raycast(_agent.transform.position, rayDetectors[i], out RaycastHit hit, 0.2f, _obstacleLayer))
            {
                if (i == 2) 
                {
                    _velocity.x = 0;
                    _velocity += -_agent.transform.right * pushBackForce;
                }
                if (i == 3)
                {
                    _velocity.x = 0;
                    _velocity += _agent.transform.right * pushBackForce;
                }
                if (i == 0) 
                {
                    _velocity.z = 0;
                    _velocity += -_agent.transform.forward * pushBackForce;
                }
                if (i == 1)
                {
                    _velocity.z = 0;
                    _velocity += _agent.transform.forward * pushBackForce;
                }
            }
            Debug.DrawRay(_agent.transform.position, rayDetectors[i] * 0.2f, Color.cyan);
        }

        return _velocity;
    }

    public bool CheckLeaderView()
    {
        Vector3 direction = (_leaderTranform.position - _agentTransform.position).normalized;

        bool hit = !Physics.Raycast(_agentTransform.position, direction, out RaycastHit hitInfo, Vector3.Distance(_agentTransform.position, _leaderTranform.position), _obstacleLayer);

        Debug.DrawRay(_agentTransform.position, direction * Vector3.Distance(_agentTransform.position, _leaderTranform.position), Color.red);

        return hit;
    }
}

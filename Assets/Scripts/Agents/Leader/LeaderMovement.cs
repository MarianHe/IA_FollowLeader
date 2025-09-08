using UnityEngine;

public class LeaderMovement : AgentMovement
{
    FlockManager FM => FlockManager.instance;

    [Header("References")]
    Leader _leader;

    public LeaderMovement(float speed, float rotationSpeed, Transform agentTransform, Agent agent, LayerMask obstacleLayer, TeamType myTeam, float visionRange, Pf_Node safeNode, LayerMask enemyTeamLayer, Leader leader)
    {
        _speed = speed;
        _rotationSpeed = rotationSpeed;
        _agentTransform = agentTransform;
        _agent = agent;
        _obstacleLayer = obstacleLayer;
        _myTeam = myTeam;
        _visionRange = visionRange;
        _safeNode = safeNode;
        _enemyTeamLayer = enemyTeamLayer;
        _leader = leader;
    }

    public void UpdateValues()
    {
        _agent._currentTeamEnemy = currentTeamEnemy;
        _agent._enemyTeamList = enemyTeamList;
    }

    public void InitializeLeaderMovement()
    {
        if (_myTeam == TeamType.blue)
        {
            enemyTeamList = GameManager.instance.greenTeamList;
        }
        else
        {
            enemyTeamList = GameManager.instance.blueTeamList;
        }
    }
}

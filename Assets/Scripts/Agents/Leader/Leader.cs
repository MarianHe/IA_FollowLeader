using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Leader : Agent
{
    #region LEADER MOVEMENT
    [Header("Values")]
    [SerializeField] float _speed;
    [SerializeField] float _rotationSpeed;
    #endregion

    [Header("Nodes")]
    [SerializeField] Pf_Node _saveClosestNode;
    [SerializeField] Pf_Node _closestNode;
    public Pf_Node goalNode;

    [Header("Const")]
    public const string Input_FollowPath = "FollowPath";

    [Header("Lists")]
    public List<Followers> followersList = new();

    [Header("References")]
    public LeaderMovement leaderMovement;
    public TravelState travelState;
    public LeaderAttack attackState;
    public LeaderEscape escapeState;

    private void Awake()
    {
        leaderMovement = new LeaderMovement(_speed, _rotationSpeed, transform, this, _obstacleLayer, _myTeam, visionRange, safeNode, _enemyTeamLayer, this);
        attackLogic = new AttackLogic(_timeForNextAttack, _dmg);
        lifeTxt = GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start()
    {
        leaderMovement.InitializeLeaderMovement();
        InitializeFSM();
        lifeTxt.text = life.ToString();
    }

    void FixedUpdate()
    {
        if (rigidbody.velocity.magnitude < 0.1f)
        {
            rigidbody.velocity = Vector3.zero;
        }
    }

    private void Update()
    {
        leaderMovement.UpdateValues();
        fsm.Update(Time.deltaTime);
        _path = leaderMovement._path;
        _saveClosestNode = _closestNode;
        _closestNode = leaderMovement.FindClosestNode();
        UpdateClosestNode();
    }

    public override void SearchComponents()
    {
        if (rigidbody == null)
        {
            rigidbody = GetComponent<Rigidbody>();
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.position * _detectionDistance);

        Gizmos.color = Color.red;

        // Dirección hacia adelante
        Vector3 forward = transform.forward * visionRange;

        // Límites de visión, aplicando rotaciones hacia la izquierda y hacia la derecha
        Vector3 leftBoundary = Quaternion.Euler(0, -fieldOfView / 2, 0) * forward; // Rotación negativa
        Vector3 rightBoundary = Quaternion.Euler(0, fieldOfView / 2, 0) * forward; // Rotación positiva

        // Dibuja las líneas de los límites izquierdo y derecho
        Gizmos.DrawLine(transform.position, transform.position + leftBoundary);
        Gizmos.DrawLine(transform.position, transform.position + rightBoundary);

        // Dibuja una esfera que representa el rango de visión
        Gizmos.DrawWireSphere(transform.position, visionRange);

    }

    public override void InitializeFSM()
    {
        travelState = new TravelState(this);
        attackState = new LeaderAttack(this);
        escapeState = new LeaderEscape(this);

        travelState.AddTransition(Input_NearEnemy, attackState);
        travelState.AddTransition(Input_LifeIsLow, escapeState);
        attackState.AddTransition(Input_LifeIsLow, escapeState);
        attackState.AddTransition(Input_EnemyScape, travelState);
        attackState.AddTransition(Input_FollowPath, travelState);
        escapeState.AddTransition(Input_LifeIsFull, travelState);
        escapeState.AddTransition(Input_LifeIsLow, escapeState);

        fsm = new FSM(travelState);
    }

    void UpdateClosestNode()
    {
        if (_saveClosestNode != _closestNode)
        {
            foreach (var follower in followersList)
            {
                follower.UpdateLeaderClosestNode(_closestNode);
            }

            _saveClosestNode = _closestNode;
        }
    }

}

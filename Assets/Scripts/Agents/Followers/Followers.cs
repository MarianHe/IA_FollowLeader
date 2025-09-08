using UnityEngine;
using TMPro;

public class Followers : Agent
{

    #region FOLLOWER MOVEMENT

    [Header("Values")]
    public float speed;
    [SerializeField] float _rotationSpeed;

    [SerializeField, Range(0f, 3f)] float _separattionWeight = 1f;
    [SerializeField, Range(0f, 2f)] float _cohesionWeight = 1f;
    [SerializeField, Range(0f, 2f)] float _alignmentWeight = 1f;

    [Header("Transform")]
    [SerializeField] public Transform _leaderTransform;
    #endregion

    #region FSM
    [Header("References")]
    FollowLeader _followLeaderState;
    FollowerAttack _attackState;
    FollowerEscape _scapeState;
    SearchLeader _searchLeaderState;

    [Header("Const")]
    public const string Input_FollowLeader = "FollowLeader";
    public const string Input_SerchLeader = "SerchLeader";
    #endregion

    [Header("Nodes")]
    public Pf_Node leaderClosestNode;

    [Header("References")]
    public FollowersMovement followerMovement;

    private void Awake()
    {
        followerMovement = new FollowersMovement(speed, _rotationSpeed, transform, this, _leaderTransform, _obstacleLayer, _separattionWeight, _cohesionWeight, _alignmentWeight, _detectionDistance, _myTeam, visionRange, safeNode, _enemyTeamLayer, _wallsLayer);
        attackLogic = new AttackLogic(_timeForNextAttack, _dmg);
        lifeTxt = GetComponentInChildren<TextMeshProUGUI>();
    }

    private void Start()
    {
        followerMovement.InitializeFollowersMovement(this);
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
        fsm.Update(Time.deltaTime);
        Death();

        _path = followerMovement._path;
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

        Gizmos.color = Color.red;

        Vector3 forward = transform.forward * visionRange;

        Vector3 leftBoundary = Quaternion.Euler(0, -fieldOfView / 2, 0) * forward;
        Vector3 rightBoundary = Quaternion.Euler(0, fieldOfView / 2, 0) * forward;

        Gizmos.DrawLine(transform.position, transform.position + leftBoundary);
        Gizmos.DrawLine(transform.position, transform.position + rightBoundary);

        Gizmos.DrawWireSphere(transform.position, visionRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position, transform.forward * _detectionDistance);

        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.forward, out hit, _detectionDistance, _obstacleLayer))
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(hit.point, 0.2f);

            Vector3 avoidDirection = Vector3.Reflect(transform.forward, hit.normal);
            Gizmos.color = Color.blue;
            Gizmos.DrawRay(hit.point, avoidDirection * _detectionDistance);
        }

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position);

        if (followerMovement != null)
        {
            if (followerMovement.CheckLeaderTeamVisibility())
            {
                Gizmos.color = Color.green;
            }
            else
            {
                Gizmos.color = Color.red;
            }

            Gizmos.DrawLine(transform.position, _leaderTransform.position);
        }
    }

    public override void InitializeFSM()
    {
        _followLeaderState = new FollowLeader(this);
        _attackState = new FollowerAttack(this);
        _scapeState = new FollowerEscape(this);
        _searchLeaderState = new SearchLeader(this);

        _followLeaderState.AddTransition(Input_NearEnemy, _attackState);
        _followLeaderState.AddTransition(Input_LifeIsLow, _scapeState);
        _followLeaderState.AddTransition(Input_SerchLeader, _searchLeaderState);
        _attackState.AddTransition(Input_FollowLeader, _followLeaderState);
        _attackState.AddTransition(Input_LifeIsLow, _scapeState);
        _attackState.AddTransition(Input_EnemyScape, _searchLeaderState);
        _scapeState.AddTransition(Input_LifeIsFull, _searchLeaderState);
        _searchLeaderState.AddTransition(Input_LifeIsLow, _scapeState);
        _searchLeaderState.AddTransition(Input_NearEnemy, _attackState);
        _searchLeaderState.AddTransition(Input_FollowLeader, _followLeaderState);


        fsm = new FSM(_followLeaderState);
    }

    void Death()
    {
        if (life <= 0)
        {
            if (_myTeam == TeamType.green)
            {
                GameManager.instance.greenTeamList.Remove(this);
            }
            else
            {
                GameManager.instance.blueTeamList.Remove(this);
            }

            FlockManager.instance.AllFallowers.Remove(this);

            GameManager.instance.UpdateTeams();

            Destroy(gameObject);
        }
    }

    public void UpdateLeaderClosestNode(Pf_Node closestNode)
    {
        leaderClosestNode = closestNode;
        if (life >= maxLife)
        {
            GameManager.instance.ContructPath(leaderClosestNode, followerMovement);
        }
        
    }

}

using System.Collections.Generic;
using UnityEngine;
using TMPro;

public enum TeamType
{
    blue,
    green
}

public abstract class Agent : MonoBehaviour, IDamageable
{

    [Header("Values")]
    [SerializeField] public float life = 100f;
    [SerializeField] public float minimumLife = 20f;
    [SerializeField] public float maxLife = 100f;
    [SerializeField] protected float _dmg = 10f;
    [SerializeField] protected float _timeForNextAttack = 1f;
    [SerializeField] protected float _timeForHeal = 1f;
    [SerializeField] protected float visionRange = 1000f;
    [SerializeField] protected float fieldOfView = 100f;
    [SerializeField] protected float _detectionDistance = 2f;
    [SerializeField] protected float _timer = 2f;

    [Header("Strings")]
    public const string Input_NearEnemy = "NearEnemy";
    public const string Input_LifeInDanger = "LifeInDanger";
    public const string Input_EnemyScape = "EnemyScape";
    public const string Input_LifeIsLow = "LifeIsLow";
    public const string Input_LifeIsFull = "LifeIsFull";

    [Header("Texts")]
    public TextMeshProUGUI lifeTxt;

    [Header("Enums")]
    [SerializeField] public TeamType _myTeam;

    [Header("Lists")]
    [SerializeField] public List<Agent> _enemyTeamList;
    public List<Pf_Node> _path = new();

    [Header("Layer Masks")]
    [SerializeField] protected LayerMask _obstacleLayer;
    [SerializeField] protected LayerMask _wallsLayer;
    [SerializeField] protected LayerMask _enemyTeamLayer;

    [Header("Nodes")]
    [SerializeField] public Pf_Node safeNode;

    [Header("References")]
    [SerializeField] public Agent _currentTeamEnemy;
    [SerializeField] public AgentMovement _agentMovement;
    public AttackLogic attackLogic;
    public FSM fsm;

    [Header("Components")]
    public Rigidbody rigidbody;

    public abstract void SearchComponents();
    public abstract void InitializeFSM();

    public void GetDamage(float dmg)
    {
        life -= dmg;
        lifeTxt.text = life.ToString();
    }

    public void GetHeal(float healAmount)
    {

        if (life < maxLife)
        {
            if (_timer <= _timeForHeal)
            {
                _timer += Time.deltaTime;
            }

            if (_timer >= _timeForHeal)
            {
                life += healAmount;
                lifeTxt.text = life.ToString();

                if (life >= maxLife)
                {
                    life = maxLife;
                    lifeTxt.text = life.ToString();
                }

                _timer = 0f;
            }
        }        
    }
}

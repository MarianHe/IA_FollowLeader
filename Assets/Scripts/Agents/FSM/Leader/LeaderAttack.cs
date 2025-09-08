using UnityEngine;

public class LeaderAttack : State
{
    [Header("References")]
    Leader _me;

    public LeaderAttack(Leader follower)
    {
        _me = follower;
    }

    protected override void OnEnter()
    {
        Debug.Log("ENTER ATTACK LEADER." + _me.name);

        GameManager.instance.ClearPath(_me);
        _me.leaderMovement._path.Clear();
    }

    protected override void OnExit()
    {
        Debug.Log("EXIT ATTACK LEADER." + _me.name);
    }

    protected override void OnUpdate(float deltaTime)
    {
        Debug.Log("UPDATE ATTACK LEADER." + _me.name);

        _me.leaderMovement.UpdateValues();
        _me.leaderMovement.CheckEnemyTeamVisibility();
        _me.leaderMovement.LookAtTarget();

        float life = _me.life;

        if (life <= _me.minimumLife)
        {
            _me.fsm.SendInput(Agent.Input_LifeIsLow);

        }
        else
        {
            if (_me.leaderMovement.CheckEnemyTeamVisibility() == false)
            {
                _me.fsm.SendInput(Agent.Input_EnemyScape);
            }
            else
            {
                _me.leaderMovement.LookAtTarget();
                _me.attackLogic.ExecuteAttack(_me._currentTeamEnemy);
            }
        }
    }
}

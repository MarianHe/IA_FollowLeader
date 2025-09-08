using UnityEngine;

public class FollowerAttack : State
{
    [Header("References")]
    Followers _me;

    public FollowerAttack(Followers follower)
    {
        _me = follower;
    }

    protected override void OnEnter()
    {
        Debug.Log("ENTER ATTACK FOLLOWER" + _me.name);

        GameManager.instance.ClearPath(_me);
        _me.followerMovement._path.Clear();
    }

    protected override void OnExit()
    {
        Debug.Log("EXIT ATTACK FOLLOWER." + _me.name);
    }

    protected override void OnUpdate(float deltaTime)
    {
        Debug.Log("UPDATE ATTACK FOLLOWER" + _me.name);

        _me.followerMovement.UpdateValues();
        _me.followerMovement.CheckEnemyTeamVisibility();
        _me.followerMovement.LookAtTarget();

        float life = _me.life;

        if (life <= _me.minimumLife)
        {
            _me.fsm.SendInput(Agent.Input_LifeIsLow);

        }
        else
        {
            if (_me.followerMovement.CheckEnemyTeamVisibility() == false)
            {
                _me.fsm.SendInput(Agent.Input_EnemyScape);
            }
            else
            {
                _me.followerMovement.LookAtTarget();
                _me.attackLogic.ExecuteAttack(_me._currentTeamEnemy);
            }
        }
    }
}

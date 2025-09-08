using UnityEngine;

public class TravelState : State
{
    [Header("References")]
    Leader _me;

    public TravelState(Leader follower)
    {
        _me = follower;
    }

    protected override void OnEnter()
    {
        Debug.Log("ENTER LEADER TRAVEL.");
    }

    protected override void OnExit()
    {
        Debug.Log("EXIT LEADER TRAVEL.");
    }

    protected override void OnUpdate(float deltaTime)
    {
        Debug.Log("UPDATE LEADER TRAVEL.");
        _me.leaderMovement.UpdateValues();
        _me.leaderMovement.FollowPath();

        float life = _me.life;

        if (life <= _me.minimumLife)
        {
            _me.fsm.SendInput(Agent.Input_LifeIsLow);

        }
        else
        {
            if (_me.leaderMovement.CheckEnemyTeamVisibility() && _me.leaderMovement._path.Count == 0)
            {
                _me.fsm.SendInput(Agent.Input_NearEnemy);
            }
        }        
    }
}

using UnityEngine;

public class LeaderEscape : State
{
    [Header("References")]
    Leader _me;

    public LeaderEscape(Leader leader)
    {
        _me = leader;
    }

    protected override void OnEnter()
    {
        Debug.Log("ENTER SCAPE." + _me.name);
        GameManager.instance.ContructPath(_me.safeNode, _me.leaderMovement);     
    }

    protected override void OnExit()
    {
        Debug.Log("EXIT SCAPE." + _me.name);
    }

    protected override void OnUpdate(float deltaTime)
    {
        Debug.Log("UPDATE SCAPE." + _me.name);

        _me.leaderMovement.FollowPath();
        _me.leaderMovement.UpdateValues();

        float life = _me.life;

        if (life >= _me.maxLife)
        {
            _me.fsm.SendInput(Agent.Input_LifeIsFull);
        }
    }
}

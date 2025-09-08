using UnityEngine;

public class FollowerEscape : State
{
    [Header("References")]
    Followers _me;

    public FollowerEscape(Followers follower)
    {
        _me = follower;
    }

    protected override void OnEnter()
    {
        Debug.Log("ENTER SCAPE." + _me.name);
        GameManager.instance.ContructPath(_me.safeNode, _me.followerMovement);
    }

    protected override void OnExit()
    {
        Debug.Log("EXIT SCAPE." + _me.name);
    }

    protected override void OnUpdate(float deltaTime)
    {
        Debug.Log("UPDATE SCAPE." + _me.name);
        _me.followerMovement.FollowPath();

        float life = _me.life;

        if (life >= _me.maxLife)
        {
            _me.fsm.SendInput(Agent.Input_LifeIsFull);
        }
    }
}

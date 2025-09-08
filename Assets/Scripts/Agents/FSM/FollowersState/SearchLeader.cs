using UnityEngine;

public class SearchLeader : State
{
    [Header ("References")]
    Followers _me;

    public SearchLeader(Followers follower)
    {
        _me = follower;
    }

    protected override void OnEnter()
    {
        Debug.Log("ENTER SERCH LEADER." + _me.name);
        GameManager.instance.ContructPath(_me.leaderClosestNode, _me.followerMovement);
    }

    protected override void OnExit()
    {
        Debug.Log("EXIT SERCH LEADER." + _me.name);
    }

    protected override void OnUpdate(float deltaTime)
    {
        Debug.Log("UPDATE SERCH LEADER." + _me.name);
        _me.followerMovement.FollowPath();

        float life = _me.life;

        if (life <= _me.minimumLife)
        {
            _me.fsm.SendInput(Agent.Input_LifeIsLow);

        }
        else
        {
            if (_me.followerMovement.CheckLeaderView())
            {
                _me.fsm.SendInput(Followers.Input_FollowLeader);
            }
            else
            {
                if (_me.followerMovement.CheckEnemyTeamVisibility())
                {
                    _me.fsm.SendInput(Agent.Input_NearEnemy);
                }
            }
        }
    }
}

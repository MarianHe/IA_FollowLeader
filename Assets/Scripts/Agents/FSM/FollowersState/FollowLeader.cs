using UnityEngine;

public class FollowLeader : State
{
    [Header("References")]
    Followers _me;

    public FollowLeader(Followers follower)
    {
        _me = follower;
    }

    protected override void OnEnter()
    {
        Debug.Log("ENTER FOLLOW LEADER." + _me.name);
    }

    protected override void OnExit()
    {
        Debug.Log("EXIT FOLLOW LEADER." + _me.name);
    }

    protected override void OnUpdate(float deltaTime)
    {
        Debug.Log("UPDATE FOLLOW LEADER." + _me.name);
        _me.followerMovement.UpdateValues();
        _me.followerMovement.FollowLeaderUpdate();

        float life = _me.life;

        if (life <= _me.minimumLife)
        {
            _me.fsm.SendInput(Agent.Input_LifeIsLow);

        }
        else
        {
            if (_me.followerMovement.CheckEnemyTeamVisibility())
            {
                if (_me._myTeam == GameManager.instance._greenLeader1._myTeam && GameManager.instance._greenLeader1._path.Count == 0)
                {
                    _me.fsm.SendInput(Agent.Input_NearEnemy);
                }
                
                if(_me._myTeam == GameManager.instance._blueLeader2._myTeam && GameManager.instance._greenLeader1._path.Count == 0)
                {
                    _me.fsm.SendInput(Agent.Input_NearEnemy);
                }
                
            }

            if (_me.followerMovement.CheckLeaderView() == false)
            {
                _me.fsm.SendInput(Followers.Input_SerchLeader);
            }
        }     
    }
}

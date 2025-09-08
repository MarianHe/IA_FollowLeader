using UnityEngine;

public class AttackLogic : MonoBehaviour
{
    [Header("Values")]
    private float _timer = 0f;
    [SerializeField] private float _waitTime = 5f;
    [SerializeField] private float _dmg = 5;

    [Header("Bools")]
    [SerializeField] private bool isAttacking = false;

    public AttackLogic(float waitTime, float dmg)
    {
        _waitTime = waitTime;
        _dmg = dmg;
    }

    public void ExecuteAttack(IDamageable _enemy)
    {
        if(_timer <= _waitTime)
        {
            _timer += Time.deltaTime;
        }

        if (_timer >= _waitTime)
        {
            PerformAttack(_enemy, _dmg);
            ResetAttack();
            _timer = 0f;
        }
    }

    private void PerformAttack(IDamageable _enemy, float dmg)
    {
        _enemy.GetDamage(dmg);
    }

    private void ResetAttack()
    {
        isAttacking = false;
        _timer = 0;
    }

}

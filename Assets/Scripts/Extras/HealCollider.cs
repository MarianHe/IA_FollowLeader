using UnityEngine;

public class HealCollider : MonoBehaviour
{
    [Header("Values")]
    public float _healAmount;

    [Header("Enums")]
    public TeamType _colliderTeamType;

    private void OnTriggerStay(Collider other)
    {
        if (other.GetComponent<Agent>() != null  && other.GetComponent<Agent>()._myTeam == _colliderTeamType)
        {
            if (other.GetComponent<IDamageable>() != null)
            {
                other.GetComponent<IDamageable>().GetHeal(_healAmount);
            }
        }
    }
}

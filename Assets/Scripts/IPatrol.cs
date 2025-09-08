using UnityEngine;

public interface IPatrol
{
    public virtual string GetNameToKey(GameObject thisGameobject)
    {
        return thisGameobject.name;
    }
}

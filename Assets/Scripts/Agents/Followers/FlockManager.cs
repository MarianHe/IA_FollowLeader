using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlockManager : MonoBehaviour
{
    [Header("Values")]
    [SerializeField] float _width;
    [SerializeField] float _hight;

    public static FlockManager instance { get; private set; }
    public List<Followers> AllFallowers { get; private set; }

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);

        AllFallowers = new List<Followers>();
    }

    public void AddBoid(Followers b) => AllFallowers.Add(b);

    public Vector3 GetPositionInBounds(Vector3 position)
    {
        float halfWidth = _width / 2;
        float halfHight = _hight / 2;

        if (position.x > halfWidth) position.x = -halfWidth;
        else if (position.x < -halfWidth) position.x = halfWidth;

        if (position.z > halfHight) position.z = -halfHight;
        else if (position.z < -halfHight) position.z = halfHight;

        return position;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(Vector2.zero, new Vector3(_width, 0, _hight));
    }
}

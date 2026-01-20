using UnityEngine;

public class PooledObject : MonoBehaviour
{
    public ObjectPool Pool { get; set; }

    public void Release()
    {
        if (Pool != null)
            Pool.ReturnToPool(this);
        else
            gameObject.SetActive(false); // fallback
    }
}

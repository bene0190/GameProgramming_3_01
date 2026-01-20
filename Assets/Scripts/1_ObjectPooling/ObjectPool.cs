using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] private int initPoolSize = 20;
    [SerializeField] private PooledObject objectToPool;

    private Stack<PooledObject> stack;

    private void Awake()
    {
        SetupPool();
    }

    private void SetupPool()
    {
        stack = new Stack<PooledObject>(initPoolSize);

        for (int i = 0; i < initPoolSize; i++)
        {
            PooledObject instance = Instantiate(objectToPool, transform);
            instance.Pool = this;
            instance.gameObject.SetActive(false);
            stack.Push(instance);
        }
    }

    public PooledObject GetPooledObject()
    {
        if (stack.Count == 0)
        {
            // Pool exhausted → expand (may allocate, but much less often)
            PooledObject newInstance = Instantiate(objectToPool, transform);
            newInstance.Pool = this;
            newInstance.gameObject.SetActive(true);
            return newInstance;
        }

        PooledObject obj = stack.Pop();
        obj.gameObject.SetActive(true);
        return obj;
    }

    public void ReturnToPool(PooledObject pooledObject)
    {
        // Safety: prevent double-release bugs
        if (pooledObject.gameObject.activeSelf == false)
        {
            // Already inactive; likely already returned
            return;
        }

        pooledObject.gameObject.SetActive(false);
        stack.Push(pooledObject);
    }
}

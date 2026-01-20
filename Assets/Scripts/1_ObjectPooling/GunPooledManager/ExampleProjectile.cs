using UnityEngine;

public class ExampleProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 30f;
    [SerializeField] private float lifetime = 2f;

    private float timer;
    private PooledObject pooledObject;

    private void Awake()
    {
        pooledObject = GetComponent<PooledObject>();
    }

    public void Fire(Vector3 direction)
    {
        timer = 0f;
        transform.forward = direction;
    }

    private void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;

        timer += Time.deltaTime;
        if (timer >= lifetime)
        {
            pooledObject.Release();
        }
    }

    private void OnDisable()
    {
        // Reset anything needed here
        timer = 0f;
    }
}

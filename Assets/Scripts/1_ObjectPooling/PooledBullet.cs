using UnityEngine;
using UnityEngine.Pool;

public class PooledBullet : MonoBehaviour
{
    [SerializeField] private float speed = 30f;
    [SerializeField] private float lifetime = 2f;

    private IObjectPool<PooledBullet> pool;
    private float timer;

    // Optional: if using Rigidbody, you must reset velocity too
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>(); // ok if none
    }

    public void SetPool(IObjectPool<PooledBullet> owningPool)
    {
        pool = owningPool;
    }

    public void Fire(Vector3 direction)
    {
        // Reset pooled state every time you reuse it
        timer = 0f;
        transform.forward = direction;

        // If you use Rigidbody movement, reset velocity/angVel here
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    private void Update()
    {
        // Simple movement
        transform.position += transform.forward * speed * Time.deltaTime;

        timer += Time.deltaTime;
        if (timer >= lifetime)
        {
            pool.Release(this); // return instead of Destroy
        }
    }

    private void OnDisable()
    {
        // Extra safety resets when returning to pool
        timer = 0f;
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}

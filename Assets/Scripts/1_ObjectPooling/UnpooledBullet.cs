using UnityEngine;

public class UnpooledBullet : MonoBehaviour
{
    [SerializeField] private float speed = 30f;
    [SerializeField] private float lifetime = 2f;

    private float timer;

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
            // Destroys objects constantly → memory churn → GC spikes
            Destroy(gameObject);
        }
    }
}

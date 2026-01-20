using UnityEngine;

public class ExampleGunCustomPool : MonoBehaviour
{
    [SerializeField] private ObjectPool pool;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 20f;

    private float nextFireTime;

    private void Update()
    {
        if (Input.GetKey(KeyCode.Space) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + 1f / fireRate;
            Shoot();
        }
    }

    private void Shoot()
    {
        PooledObject po = pool.GetPooledObject();
        po.transform.SetPositionAndRotation(firePoint.position, firePoint.rotation);

        ExampleProjectile projectile = po.GetComponent<ExampleProjectile>();
        projectile.Fire(firePoint.forward);
    }
}

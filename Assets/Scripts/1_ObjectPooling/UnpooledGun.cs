using UnityEngine;

public class UnpooledGun : MonoBehaviour
{
    [SerializeField] private UnpooledBullet bulletPrefab;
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
        // Creates a brand new object every shot
        UnpooledBullet bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        bullet.Fire(firePoint.forward);
    }
}

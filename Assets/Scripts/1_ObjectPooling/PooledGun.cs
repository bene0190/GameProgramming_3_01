using UnityEngine; // Gives access to Unity’s core types like MonoBehaviour, Transform, Time, Input, etc.
using UnityEngine.Pool; // Gives access to Unity’s built-in object pooling system (ObjectPool, IObjectPool).

public class PooledGun : MonoBehaviour // Defines a component script (attachable to a GameObject) called PooledGun.
{
    [Header("Prefab & spawn")] // Inspector label to visually group the next fields.
    [SerializeField] private PooledBullet bulletPrefab; // Reference to the bullet prefab that will be spawned/pulled from the pool.
    [SerializeField] private Transform firePoint; // The transform where bullets will spawn (position + rotation).

    [Header("Fire settings")] // Inspector label to group fire-related settings.
    [SerializeField] private float fireRate = 20f; // Bullets per second (20 = 20 shots per second).

    [Header("Pool settings")] // Inspector label to group pooling-related settings.
    [SerializeField] private bool collectionCheck = true; // Enables safety checks (detects double-release errors) but costs a bit of performance.
    [SerializeField] private int defaultCapacity = 50; // How many bullets the pool pre-allocates/keeps ready by default.
    [SerializeField] private int maxSize = 200; // Maximum bullets the pool will keep; beyond this, extra bullets may be destroyed.

    private IObjectPool<PooledBullet> pool; // The pool interface that will manage getting/releasing bullets.
    private float nextFireTime; // The next time (in seconds since start) when shooting is allowed.

    private void Awake() // Unity event called when the object is initialized (before Start).
    {
        pool = new ObjectPool<PooledBullet>( // Creates a new ObjectPool for PooledBullet objects.
            createFunc: CreateBullet, // Function called when the pool needs a new bullet instance (pool expands).
            actionOnGet: OnGetBullet, // Function called whenever a bullet is taken out of the pool.
            actionOnRelease: OnReleaseBullet, // Function called whenever a bullet is returned to the pool.
            actionOnDestroy: OnDestroyBullet, // Function called when the pool decides to destroy a bullet (excess beyond maxSize).
            collectionCheck: collectionCheck, // Uses the inspector value to toggle error-checking for invalid pool usage.
            defaultCapacity: defaultCapacity, // Uses the inspector value for initial/default pool capacity.
            maxSize: maxSize // Uses the inspector value for maximum pool size before destroying extra instances.
        );
    }

    private PooledBullet CreateBullet() // Factory method for creating a new bullet when the pool has none available.
    {
        // Only called when pool needs to expand // Comment: this runs only if the pool is empty and must create more bullets.
        PooledBullet bullet = Instantiate(bulletPrefab); // Instantiates a new bullet from the prefab.
        bullet.SetPool(pool); // Gives the bullet a reference to this pool so it can release itself later (common pooling pattern).
        return bullet; // Returns the created bullet back to the pool system.
    }

    private void OnGetBullet(PooledBullet bullet) // Runs when a bullet is retrieved from the pool.
    {
        // Called whenever pool hands an object out // Comment: this is the “activate/setup when used” callback.
        bullet.gameObject.SetActive(true); // Ensures the bullet is active/visible/functional in the scene.
    }

    private void OnReleaseBullet(PooledBullet bullet) // Runs when a bullet is released/returned to the pool.
    {
        // Called whenever an object is returned // Comment: this is the “cleanup/deactivate when stored” callback.
        bullet.gameObject.SetActive(false); // Disables the bullet so it’s not visible or interacting while pooled.
    }

    private void OnDestroyBullet(PooledBullet bullet) // Runs when the pool decides to permanently remove a bullet.
    {
        // Called only if over maxSize and pool destroys excess // Comment: happens if too many bullets exist and pool trims.
        Destroy(bullet.gameObject); // Destroys the bullet GameObject to free memory/resources.
    }

    private void Update() // Unity event called once per frame.
    {
        if (Input.GetKey(KeyCode.Space) && Time.time >= nextFireTime) // If Space is held AND we’re past the fire cooldown time...
        {
            nextFireTime = Time.time + 1f / fireRate; // Calculates the next allowed fire time based on fireRate (shots per second).
            PooledBullet bullet = pool.Get(); // Gets a bullet from the pool (creates one if needed).
            bullet.transform.SetPositionAndRotation(firePoint.position, firePoint.rotation); // Moves and rotates the bullet to the firePoint.
            bullet.Fire(firePoint.forward); // Tells the bullet to start moving/behaving forward from the firePoint direction.
        }
    }

    private void Shoot() // Empty helper method stub (not currently used).
    {

    }
}

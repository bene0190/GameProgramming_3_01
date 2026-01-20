using UnityEngine; // Imports Unity base types like MonoBehaviour, Input, Transform.

public class EnemySpawner_Factory : MonoBehaviour // Spawner that delegates creation to a factory.
{ // Opens class scope.
    [SerializeField] private EnemyFactory enemyFactory; // Reference to the EnemyFactory (assign in Inspector).
    [SerializeField] private Transform spawnPoint; // Reference to the spawn point location (assign in Inspector).

    private void Update() // Called once per frame by Unity.
    { // Opens Update scope.
        if (Input.GetKeyDown(KeyCode.Alpha1)) // Checks if key "1" was pressed this frame.
        { // Opens if scope.
            enemyFactory.CreateEnemy(EnemyType.Melee, spawnPoint.position, spawnPoint.rotation); // Asks factory to create a melee enemy.
        } // Closes if scope.

        if (Input.GetKeyDown(KeyCode.Alpha2)) // Checks if key "2" was pressed this frame.
        { // Opens if scope.
            enemyFactory.CreateEnemy(EnemyType.Ranged, spawnPoint.position, spawnPoint.rotation); // Asks factory to create a ranged enemy.
        } // Closes if scope.

        if (Input.GetKeyDown(KeyCode.Alpha3)) // Checks if key "3" was pressed this frame.
        { // Opens if scope.
            enemyFactory.CreateEnemy(EnemyType.Boss, spawnPoint.position, spawnPoint.rotation); // Asks factory to create a boss enemy.
        } // Closes if scope.
    } // Closes Update scope.
} // Closes class scope.

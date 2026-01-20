using UnityEngine; // Imports Unity core types like GameObject, MonoBehaviour, Input, etc.

public class EnemySpawner_NoFactory : MonoBehaviour // Defines a MonoBehaviour class that can be attached to a GameObject.
{ // Opens the class scope.
    public GameObject meleeEnemyPrefab; // Reference to the melee enemy prefab set in the Inspector.
    public GameObject rangedEnemyPrefab; // Reference to the ranged enemy prefab set in the Inspector.
    public GameObject bossEnemyPrefab; // Reference to the boss enemy prefab set in the Inspector.

    public Transform spawnPoint; // Where enemies will spawn from (assign in Inspector).

    private void Update() // Unity calls Update once per frame.
    { // Opens Update scope.
        if (Input.GetKeyDown(KeyCode.Alpha1)) // Checks if key "1" was pressed this frame.
        { // Opens if scope for key "1".
            SpawnEnemy("Melee"); // Spawns a melee enemy using a string label.
        } // Closes if scope.

        if (Input.GetKeyDown(KeyCode.Alpha2)) // Checks if key "2" was pressed this frame.
        { // Opens if scope for key "2".
            SpawnEnemy("Ranged"); // Spawns a ranged enemy using a string label.
        } // Closes if scope.

        if (Input.GetKeyDown(KeyCode.Alpha3)) // Checks if key "3" was pressed this frame.
        { // Opens if scope for key "3".
            SpawnEnemy("Boss"); // Spawns a boss enemy using a string label.
        } // Closes if scope.
    } // Closes Update scope.

    private void SpawnEnemy(string type) // Creates an enemy based on a string type identifier.
    { // Opens SpawnEnemy scope.
        GameObject prefabToSpawn = null; // Prepares a variable to hold which prefab we will instantiate.

        switch (type) // Chooses behavior based on the enemy type string.
        { // Opens switch scope.
            case "Melee": // Matches if type equals "Melee".
                prefabToSpawn = meleeEnemyPrefab; // Sets the prefab to the melee prefab reference.
                break; // Exits the switch case.
            case "Ranged": // Matches if type equals "Ranged".
                prefabToSpawn = rangedEnemyPrefab; // Sets the prefab to the ranged prefab reference.
                break; // Exits the switch case.
            case "Boss": // Matches if type equals "Boss".
                prefabToSpawn = bossEnemyPrefab; // Sets the prefab to the boss prefab reference.
                break; // Exits the switch case.
            default: // Runs if none of the cases matched.
                Debug.LogError("Unknown enemy type: " + type); // Logs an error so we notice invalid input.
                break; // Exits the switch default.
        } // Closes switch scope.

        if (prefabToSpawn == null) // Checks if we failed to select a valid prefab.
        { // Opens null-check scope.
            return; // Stops the method early to avoid instantiating null.
        } // Closes null-check scope.

        Instantiate(prefabToSpawn, spawnPoint.position, spawnPoint.rotation); // Creates the enemy in the scene at the spawn point.
    } // Closes SpawnEnemy scope.
} // Closes class scope.

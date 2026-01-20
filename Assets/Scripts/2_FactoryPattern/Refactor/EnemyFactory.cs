using System; // Imports basic system types like Exception and Serializable.
using UnityEngine; // Imports Unity types like GameObject and MonoBehaviour.

public class EnemyFactory : MonoBehaviour // A factory that owns the logic for creating enemies.
{ // Opens class scope.
    [Serializable] // Allows this nested class to show in the Unity Inspector.
    public class EnemyPrefabEntry // Represents one mapping between a type and its prefab.
    { // Opens nested class scope.
        public EnemyType type; // The enemy type key for this entry.
        public GameObject prefab; // The prefab value for this entry.
    } // Closes nested class scope.

    [SerializeField] private EnemyPrefabEntry[] prefabEntries; // Inspector list of mappings from EnemyType to prefab.

    public GameObject CreateEnemy(EnemyType type, Vector3 position, Quaternion rotation) // Creates an enemy of a given type at a position/rotation.
    { // Opens CreateEnemy scope.
        GameObject prefab = GetPrefab(type); // Gets the prefab associated with the requested type.
        if (prefab == null) // Checks if we couldn't find a prefab.
        { // Opens null-check scope.
            Debug.LogError("No prefab configured for enemy type: " + type); // Logs an error for missing factory configuration.
            return null; // Returns null so callers can handle failure.
        } // Closes null-check scope.

        return Instantiate(prefab, position, rotation); // Instantiates and returns the created enemy object.
    } // Closes CreateEnemy scope.

    private GameObject GetPrefab(EnemyType type) // Looks up the prefab for a given type.
    { // Opens GetPrefab scope.
        for (int i = 0; i < prefabEntries.Length; i++) // Iterates through all configured entries.
        { // Opens loop scope.
            if (prefabEntries[i].type == type) // Checks if this entry matches the requested type.
            { // Opens match scope.
                return prefabEntries[i].prefab; // Returns the matching prefab.
            } // Closes match scope.
        } // Closes loop scope.

        return null; // Returns null if no entry matched.
    } // Closes GetPrefab scope.
} // Closes class scope.

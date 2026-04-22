using System.Collections.Generic;
using UnityEngine;

public class SpawnCode : MonoBehaviour
{
    [SerializeField] private List<GameObject> collectableTemplates;
    [SerializeField] private float spawnCooldown = 2f;
    [SerializeField] private BoxCollider Spawner; // define spawn area in Inspector

    private float spawnTimer = 0f;

    void SpawnCollectable(int index)
    {
        Debug.Assert(collectableTemplates.Count > 0, "Nothing to collect...");

        Vector3 randomPosition = new Vector3(
            Random.Range(Spawner.bounds.min.x, Spawner.bounds.max.x),
            Random.Range(Spawner.bounds.min.y, Spawner.bounds.max.y),
            Random.Range(Spawner.bounds.min.z, Spawner.bounds.max.z)
        );

        GameObject clone = Instantiate(collectableTemplates[index], randomPosition, Quaternion.identity);
        clone.SetActive(true);
    }

    void Update()
    {
        spawnTimer -= Time.deltaTime;

        if (spawnTimer < 0f)
        {
            SpawnCollectable(Random.Range(0, collectableTemplates.Count));
            spawnTimer = spawnCooldown;
        }
    }
}

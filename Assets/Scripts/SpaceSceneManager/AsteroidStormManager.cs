using UnityEngine;
using System.Collections;

public class AsteroidStormManager : MonoBehaviour
{
    public BlueprintStructure[] blueprints;
    public float stormDuration = 3f;
    public float shakeIntensity = 0.1f;

    public GameObject asteroidPrefab;
public int asteroidCount = 10;
public float spawnRadius = 10f;

    public void TriggerStorm()
    {
       StartCoroutine(ShakeBlueprints());
    SpawnAsteroids(); // 🌑 Add this
    }

    IEnumerator ShakeBlueprints()
    {
        float timer = 0f;

        Vector3[] originalPositions = new Vector3[blueprints.Length];
        for (int i = 0; i < blueprints.Length; i++)
            originalPositions[i] = blueprints[i].transform.position;

        while (timer < stormDuration)
        {
            for (int i = 0; i < blueprints.Length; i++)
            {
                if (!blueprints[i].IsCompleted())
                {
                    Vector3 randomOffset = Random.insideUnitSphere * shakeIntensity;
                    randomOffset.y = 0f; // optional: shake only in XZ
                    blueprints[i].transform.position = originalPositions[i] + randomOffset;
                }
            }

            timer += Time.deltaTime;
            yield return null;
        }

        for (int i = 0; i < blueprints.Length; i++)
            blueprints[i].transform.position = originalPositions[i];
    }
    void SpawnAsteroids()
{
    for (int i = 0; i < asteroidCount; i++)
    {
        Vector3 randomPos = transform.position + Random.onUnitSphere * spawnRadius;
        GameObject asteroid = Instantiate(asteroidPrefab, randomPos, Random.rotation);
        
        Rigidbody rb = asteroid.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Random.onUnitSphere * 5f;
        }

        Destroy(asteroid, 6f); // ☄️ auto-destroy after flying past
    }
}
}
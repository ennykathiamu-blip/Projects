using UnityEngine;

public class RockSpawner : MonoBehaviour
{
    public GameObject rockPrefab;
    public float spawnRate = 2.5f;
    public int numberOfRocks = 2;
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnRate)
        {
            SpawnMultipleRocks();
            timer = 0f;
        }
    }

    void SpawnMultipleRocks()
    {
        for (int i = 0; i < numberOfRocks; i++)
        {
            GameObject rock = Instantiate(rockPrefab);
            float randomX = Random.Range(-2.5f, 2.5f);
            rock.transform.position = new Vector3(randomX, 10f, 0f);
        }
    }
}
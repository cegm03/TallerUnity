using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public GameObject goodItemPrefab;
    public GameObject badItemPrefab;

    public float spawnRate = 1f;
    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            SpawnItem();
            timer = 0f;
        }
    }

    void SpawnItem()
    {
        int r = Random.Range(0, 100);

        if (r < 70)
            Instantiate(goodItemPrefab, transform.position, Quaternion.identity);
        else
            Instantiate(badItemPrefab, transform.position, Quaternion.identity);
    }
}

using UnityEngine;

public class MovingSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject goodItemPrefab;
    public GameObject badItemPrefab;
    public float spawnRate = 1f;

    [Header("Spawner Movement")]
    public float moveSpeed = 2f;
    private Vector2 direction;

    // Límites de la cámara
    private float minX, maxX, minY, maxY;

    private float spawnTimer;

    void Start()
    {
        // Dirección aleatoria inicial
        direction = Random.insideUnitCircle.normalized;

        // Obtener límites de la cámara
        Camera cam = Camera.main;
        Vector2 bounds = cam.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, cam.transform.position.z));

        minX = -bounds.x + 0.5f;
        maxX =  bounds.x - 0.5f;
        minY = -bounds.y + 0.5f;
        maxY =  bounds.y - 0.5f;
    }

    void Update()
    {
        MoveSpawner();
        SpawnItems();
    }

    void MoveSpawner()
    {
        transform.Translate(direction * moveSpeed * Time.deltaTime);

        // Rebote en bordes
        Vector2 pos = transform.position;

        if (pos.x <= minX || pos.x >= maxX)
            direction.x *= -1;

        if (pos.y <= minY || pos.y >= maxY)
            direction.y *= -1;
    }

    void SpawnItems()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnRate)
        {
            int r = Random.Range(0, 100);

            if (r < 70)
                Instantiate(goodItemPrefab, transform.position, Quaternion.identity);
            else
                Instantiate(badItemPrefab, transform.position, Quaternion.identity);

            spawnTimer = 0f;
        }
    }
}

using UnityEngine;

public class MovingItem : MonoBehaviour
{
    public float speed = 2f;
    Vector2 direction;

    void Start()
    {
        direction = Random.insideUnitCircle.normalized;
        Destroy(gameObject, 5f); // desaparece a los 5s
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);

        // Rebote con los límites de la pantalla
        Vector2 pos = transform.position;

        if (pos.x > 8 || pos.x < -8) direction.x *= -1;
        if (pos.y > 4 || pos.y < -4) direction.y *= -1;
    }
}

using UnityEngine;

public class PlayerCollector : MonoBehaviour
{
    public int score = 0;
    public int badCount = 0;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Good"))
        {
            score++;
            Destroy(collision.gameObject);
        }
        else if (collision.CompareTag("Bad"))
        {
            badCount++;

            Destroy(collision.gameObject);

            if (badCount >= 3)
            {
                Debug.Log("¡Has muerto!");
                // Aquí puedes cargar GameOver o reiniciar
            }
        }
    }
}

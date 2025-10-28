using UnityEngine;

public class Projectile : MonoBehaviour
{
    private bool hitSomething = false;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (hitSomething) return;

        // Si golpea el c�rculo
        if (collision.gameObject.CompareTag("Circle"))
        {
            hitSomething = true;

            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            rb.isKinematic = true;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;

            // Guardamos la rotación actual y la mantenemos fija
            transform.rotation = Quaternion.identity;

            // La anclamos al círculo (sin girar más)
            transform.SetParent(collision.transform, worldPositionStays: true);

            MathCircleLevel2 circleScript = collision.gameObject.GetComponent<MathCircleLevel2>();
            if (circleScript != null)
            {
                Debug.Log("Impacto registrado.");
                circleScript.RegisterHit(transform.position);
            }
        }

        // Si golpea otra c�psula, pierdes
        else if (collision.gameObject.CompareTag("Projectile"))
        {
            Debug.Log("Has chocado con otra c�psula. GAME OVER!");
            // Aqu� podr�as recargar la escena, por ahora solo lo indica en consola.
        }
    }
}

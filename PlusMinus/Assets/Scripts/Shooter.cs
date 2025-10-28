using UnityEngine;

public class Shooter : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform shootPoint;
    public float shootForce = 12f;
    public float cooldown = 0.3f;

    private float lastShotTime;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && Time.time - lastShotTime > cooldown)
        {
            Shoot();
            lastShotTime = Time.time;
        }
    }

    void Shoot()
    {
        GameObject newProjectile = Instantiate(projectilePrefab, shootPoint.position, shootPoint.rotation);
        Rigidbody2D rb = newProjectile.GetComponent<Rigidbody2D>();
        rb.linearVelocity = shootPoint.up * shootForce;
    }
}

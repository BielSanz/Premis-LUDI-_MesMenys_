using UnityEngine;
using UnityEngine.EventSystems;

public class Shooter : MonoBehaviour
{
    public GameObject ballPrefab;
    public Transform shootPoint;

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Instantiate(ballPrefab, shootPoint.position, Quaternion.identity);
    }
}

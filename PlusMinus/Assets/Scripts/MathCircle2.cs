using UnityEngine;
using TMPro;

public class MathCircleLevel2 : MonoBehaviour
{
    [Header("Rotación del círculo")]
    public float rotationSpeed = 50f;

    [Header("Referencias visuales")]
    public Transform circleSprite;            // El sprite del círculo
    public Transform equationCanvas;          // El canvas que contiene los textos
    public TextMeshProUGUI equation1TMP;
    public TextMeshProUGUI equation2TMP;

    [Header("Cálculos y respuestas")]
    public int answer1 = 5;
    public int answer2 = 6;

    private int hitsSegment1 = 0;
    private int hitsSegment2 = 0;

    [Header("Segmentos (en grados)")]
    public float segment1Start = 0f;
    public float segment1End = 180f;
    public float segment2Start = 180f;
    public float segment2End = 360f;

    private bool completed1 = false;
    private bool completed2 = false;

    void Update()
    {
        // Girar el sprite del círculo sobre sí mismo
        if (circleSprite)
            circleSprite.Rotate(0, 0, rotationSpeed * Time.deltaTime);

        // Mantener el canvas y los textos fijos (sin rotación)
        if (equationCanvas)
            equationCanvas.rotation = Quaternion.identity;
    }

    public void RegisterHit(Vector3 hitPosition)
    {
        Vector3 dir = hitPosition - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        if (angle < 0) angle += 360f;

        // Determina en qué mitad cayó
        if (angle >= segment1Start && angle < segment1End)
        {
            hitsSegment1++;
            Debug.Log("Golpe en segmento 1: " + hitsSegment1);
            if (hitsSegment1 >= answer1) completed1 = true;
        }
        else if (angle >= segment2Start && angle < segment2End)
        {
            hitsSegment2++;
            Debug.Log("Golpe en segmento 2: " + hitsSegment2);
            if (hitsSegment2 >= answer2) completed2 = true;
        }

        // Si ambos completados victoria
        if (completed1 && completed2)
        {
            Debug.Log("¡Nivel 2 completado!");
            rotationSpeed = 0f;
        }
    }
}

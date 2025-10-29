using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class MathCircleLevel2 : MonoBehaviour
{
    [Header("Segmentos y cálculos")]
    public TextMeshPro segment1Text;   // Texto del cálculo superior
    public TextMeshPro segment2Text;   // Texto del cálculo inferior

    [Header("Resultados y objetivos")]
    public int result1 = 5;
    public int result2 = 4;
    public int segment1Target = 5;
    public int segment2Target = 4;

    [Header("Textos de progreso (opcional)")]
    public TextMeshPro segment1HitsText;
    public TextMeshPro segment2HitsText;

    [Header("Rotación del círculo")]
    public float rotationSpeed = 60f;

    [Header("Ajustes angulares")]
    // Por defecto: semicirculos (media superior y media inferior)
    public float segment1Start = 0f;    // inicio segmento 1 (grados)
    public float segment1End = 180f;    // fin segmento 1 (grados)
    public float segment2Start = 180f;  // inicio segmento 2
    public float segment2End = 360f;    // fin segmento 2

    [Header("Compensación del sprite (offset si tu sprite tiene 0° hacia abajo)")]
    public float spriteAngleOffset = 90f; // deja 90 si tu sprite tiene el 0° visual hacia abajo

    private int hitsSegment1 = 0;
    private int hitsSegment2 = 0;
    private bool completed = false;

    void Start()
    {
        if (segment1Text != null) segment1Text.text = "2 + 3";
        if (segment2Text != null) segment2Text.text = "2 + 2";

        UpdateSegmentText(segment1HitsText, hitsSegment1, segment1Target);
        UpdateSegmentText(segment2HitsText, hitsSegment2, segment2Target);
    }

    void Update()
    {
        if (!completed)
            transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
    }

    // Función robusta que detecta si 'angle' está entre start y end
    // soporta casos donde start > end (cruza 0°)
    bool AngleInRange(float angle, float start, float end)
    {
        angle = (angle + 360f) % 360f;
        start = (start + 360f) % 360f;
        end = (end + 360f) % 360f;

        if (start <= end)
            return angle >= start && angle <= end;
        else
            return angle >= start || angle <= end;
    }

    // Llamar aquí desde Projectile cuando se engancha
    public void RegisterHit(Vector2 hitPosition)
    {
        Vector2 dir = hitPosition - (Vector2)transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        if (angle < 0f) angle += 360f;

        // Compensa rotación del transform y offset del sprite
        float adjustedAngle = (angle - transform.eulerAngles.z + spriteAngleOffset + 360f) % 360f;

        Debug.DrawRay(transform.position, dir.normalized * 3f, Color.red, 2f);
        Debug.Log($"Ángulo real: {angle:F1}° — ajustado: {adjustedAngle:F1}°");

        // Comprobamos semicírculos con AngleInRange
        if (AngleInRange(adjustedAngle, segment1Start, segment1End))
        {
            Debug.Log(" Segmento 1 (superior) hiteado");
            hitsSegment1++;
            UpdateSegmentText(segment1HitsText, hitsSegment1, segment1Target);
            CheckCompletion();
        }
        else if (AngleInRange(adjustedAngle, segment2Start, segment2End))
        {
            Debug.Log(" Segmento 2 (inferior) hiteado");
            hitsSegment2++;
            UpdateSegmentText(segment2HitsText, hitsSegment2, segment2Target);
            CheckCompletion();
        }
        else
        {
            Debug.Log($" Fuera de segmentos — ángulo ajustado: {adjustedAngle:F1}°");
        }
    }

    void UpdateSegmentText(TextMeshPro text, int hits, int target)
    {
        if (text != null) text.text = $"{hits} / {target}";
    }

    void CheckCompletion()
    {
        if (!completed && hitsSegment1 >= segment1Target && hitsSegment2 >= segment2Target)
        {
            completed = true;
            rotationSpeed = 0f;
            Debug.Log(" Nivel completado!");
            
            
            StartCoroutine(ReturnToMenu());
        }
    }

    IEnumerator ReturnToMenu()
    {
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene("MenuScene");
    }
}

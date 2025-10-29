using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MathCircleLevel2 : MonoBehaviour
{
    [Header("Segmentos y cálculos")]
    public TextMeshPro segment1Text;
    public TextMeshPro segment2Text;

    [Header("Resultados y objetivos")]
    public int segment1Target = 5;
    public int segment2Target = 4;

    [Header("Textos de progreso (opcional)")]
    public TextMeshPro segment1HitsText;
    public TextMeshPro segment2HitsText;

    [Header("UI Resultado")]
    public GameObject completedTextObject;
    public GameObject errorTextObject;

    [Header("Rotación del círculo")]
    public float rotationSpeed = 60f;

    [Header("Ajustes angulares (semicírculos por defecto)")]
    public float segment1Start = 0f;
    public float segment1End = 180f;
    public float segment2Start = 180f;
    public float segment2End = 360f;

    [Header("Compensación del sprite (ajusta si tu sprite tiene 0° hacia abajo)")]
    public float spriteAngleOffset = 90f;

    [Header("Delay antes de reiniciar / volver al menú")]
    public float endDelay = 1.5f;

    private int hitsSegment1 = 0;
    private int hitsSegment2 = 0;
    private bool completed = false;
    private bool calculationError = false;

    void Start()
    {
        if (segment1Text != null) segment1Text.text = "2 + 3";
        if (segment2Text != null) segment2Text.text = "2 + 2";

        UpdateSegmentText(segment1HitsText, hitsSegment1, segment1Target);
        UpdateSegmentText(segment2HitsText, hitsSegment2, segment2Target);

        if (completedTextObject != null) completedTextObject.SetActive(false);
        if (errorTextObject != null) errorTextObject.SetActive(false);
    }

    void Update()
    {
        if (!completed && !calculationError)
            transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
    }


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

    // Llamar desde el proyectil al impactar
    public void RegisterHit(Vector2 hitPosition)
    {
        if (completed || calculationError) return;

        Vector2 dir = hitPosition - (Vector2)transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        if (angle < 0f) angle += 360f;

        float adjustedAngle = (angle - transform.eulerAngles.z + spriteAngleOffset + 360f) % 360f;

        Debug.DrawRay(transform.position, dir.normalized * 3f, Color.red, 2f);
        Debug.Log($"Ángulo real: {angle:F1}° — ajustado: {adjustedAngle:F1}°");

       
        if (AngleInRange(adjustedAngle, segment1Start, segment1End))
        {
            hitsSegment1++;
            UpdateSegmentText(segment1HitsText, hitsSegment1, segment1Target);
            Debug.Log($"Segmento 1 hit: {hitsSegment1}/{segment1Target}");

          
            if (hitsSegment1 > segment1Target)
            {
                CalculationError("segmento 1");
                return;
            }
        }
    
        else if (AngleInRange(adjustedAngle, segment2Start, segment2End))
        {
            hitsSegment2++;
            UpdateSegmentText(segment2HitsText, hitsSegment2, segment2Target);
            Debug.Log($"Segmento 2 hit: {hitsSegment2}/{segment2Target}");

            if (hitsSegment2 > segment2Target)
            {
                CalculationError("segmento 2");
                return;
            }
        }
        else
        {
            Debug.Log($"Fuera de segmentos — ángulo ajustado: {adjustedAngle:F1}°");
        }


        CheckCompletion();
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
            Debug.Log("Nivel completado!");

            if (completedTextObject != null)
                completedTextObject.SetActive(true);

 
            StartCoroutine(ReturnToMenuAfterDelay());
        }
    }

    void CalculationError(string causeSegment)
    {
        calculationError = true;
        rotationSpeed = 0f;
        Debug.Log($"CÁLCULO ERRÓNEO en {causeSegment} — reiniciando nivel.");

        if (errorTextObject != null)
            errorTextObject.SetActive(true);

        StartCoroutine(RestartLevelAfterDelay());
    }

    IEnumerator RestartLevelAfterDelay()
    {
        yield return new WaitForSeconds(endDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    IEnumerator ReturnToMenuAfterDelay()
    {
        yield return new WaitForSeconds(endDelay);

        SceneManager.LoadScene("MenuScene");
    }
}

using UnityEngine;

public class ControllerPanel : MonoBehaviour
{
    public GameObject panelParaAlternar;


    public void AlternarPanelPausa()
    {

        bool panelEstaActivo = !panelParaAlternar.activeSelf;
        panelParaAlternar.SetActive(panelEstaActivo);


        if (panelEstaActivo)
        {

            Time.timeScale = 0f;
        }
        else
        {

            Time.timeScale = 1f;
        }
    }


    void Start()
    {

        panelParaAlternar.SetActive(false);
        Time.timeScale = 1f;
    }
}
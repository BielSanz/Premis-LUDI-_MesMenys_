using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectorManager : MonoBehaviour
{
    public Button level1Button;
    public Button level2Button;
    public Button Level3Button;

    private void Start()
    {
        if (level1Button)
            level1Button.onClick.AddListener(() => LoadLevel("Level1"));

        if (level2Button)
            level2Button.onClick.AddListener(() => LoadLevel("Level2"));

        if (Level3Button)
            Level3Button.onClick.AddListener(() => LoadLevel("Level3"));

    }

    public void LoadLevel(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
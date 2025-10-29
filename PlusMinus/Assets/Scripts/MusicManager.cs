using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance; // Para acceder desde cualquier script
    private AudioSource audioSource;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.loop = true;
        audioSource.playOnAwake = true;
        audioSource.volume = PlayerPrefs.GetFloat("MusicVolume", 0.5f); // Cargar volumen guardado
        audioSource.Play();
    }

    public void SetVolume(float volume)
    {
        audioSource.volume = volume;
        PlayerPrefs.SetFloat("MusicVolume", volume); // Guardar volumen
    }

    public float GetVolume()
    {
        return audioSource.volume;
    }
}

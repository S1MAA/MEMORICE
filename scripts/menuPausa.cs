using UnityEngine;
using UnityEngine.SceneManagement;  // 🔑 Necesario para recargar la escena

public class MenuPausa : MonoBehaviour
{
    [SerializeField] private GameObject botonPausa;
    [SerializeField] private GameObject menuPausa;

    private AudioSource[] audioSources;

    private void Start()
    {
        // Nos aseguramos de que el juego comience en "tiempo normal"
        Time.timeScale = 1f;
        // Desactivamos el menú de pausa
        menuPausa.SetActive(false);
        // Activamos el botón de pausa
        botonPausa.SetActive(true);

        // Obtenemos todos los audios de la escena
        audioSources = FindObjectsOfType<AudioSource>();
    }

    public void Pausa()
    {
        Time.timeScale = 0f;
        botonPausa.SetActive(false);
        menuPausa.SetActive(true);

        // Pausar todos los audios
        foreach (AudioSource audio in audioSources)
        {
            if (audio.isPlaying)
            {
                audio.Pause();
            }
        }
    }

    public void Reanudar()
    {
        Time.timeScale = 1f;
        botonPausa.SetActive(true);
        menuPausa.SetActive(false);

        // Reanudar todos los audios pausados
        foreach (AudioSource audio in audioSources)
        {
            if (!audio.isPlaying)
            {
                audio.UnPause();
            }
        }
    }

    public void Reiniciar()
    {
        // Siempre vuelve a tiempo normal antes de recargar
        Time.timeScale = 1f;

        // (Opcional) Corta audios para evitar “colas” al recargar
        foreach (AudioSource audio in FindObjectsOfType<AudioSource>())
        {
            if (audio) audio.Stop();
        }

        var active = SceneManager.GetActiveScene();
        Debug.Log($"Reiniciar: intentando recargar escena '{active.name}' (buildIndex={active.buildIndex})");

        // Si la escena no está en Build Settings, buildIndex será -1.
        if (active.buildIndex < 0)
        {
            Debug.LogWarning("La escena activa NO está en Build Settings. Probando cargar por nombre...");
            SceneManager.LoadScene(active.name, LoadSceneMode.Single);
            return;
        }

        SceneManager.LoadScene(active.buildIndex, LoadSceneMode.Single);
    }

    public void Cerrar()
    {
        Debug.Log("Cerrando Ludics Memorice");
        Application.Quit();
    }
}

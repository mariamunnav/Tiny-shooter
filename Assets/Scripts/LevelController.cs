using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para gestionar la recarga de escenas

public class LevelController : MonoBehaviour
{
    // Variables declaradas a nivel de clase
    private bool isReload;
    [SerializeField] private float reloadLapseTime = 2f; // Tiempo de espera antes de recargar (en segundos)

    void Update()
    {
        if (isReload)
        {
            isReload = false;
            Invoke("ReloadLevel", reloadLapseTime);
        }
    }

    public void TriggerReloadLevel()
    {
        isReload = true;
    }

    void ReloadLevel()
        {
        int CurrentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(CurrentScene);
    }

    //Para pasar al siguiente nivel al llegar a la meta (Nivel 1 -> Nivel 2)
    public void TriggerNextLevel()
    {
        int CurrentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(CurrentScene + 1);
    }
}

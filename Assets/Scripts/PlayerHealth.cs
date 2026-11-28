using Unity.VisualScripting;
using UnityEngine;
//Para poder usar Image[] y ponerla en la interfaz de usuario (UI)
using UnityEngine.UI;


public class PlayerHealth : MonoBehaviour
{
    //Inicializo nº de vidas
    //Lista donde se guardan las imágenes de los corazones
    [SerializeField] Image[] _livesBar;
    //Vidas actuales
    [Range (0, 3)] public int _lives;
    //Para reiniciar al morir necesito controlar escenas/niveles
    [SerializeField] private LevelController _levelController;
    //Para las partículas efecto sangre
    [SerializeField] private GameObject _blood;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Esto es para volver a reiniciar las vidas a 3 cuando paso al nivel 2
        if (_livesBar != null && _livesBar.Length > 0)
        {
            _lives = _livesBar.Length;
        }
        else
        {
            _lives = 3;
        }
        // UpdateLivesBar() solo lee el valor de _lives para encender o apagar los iconos, 
        // pero no modifica el número _lives entre niveles. Por tanto no se restauran al empezar de nuevo
        UpdateLivesBar();        
    }
    
    public void TakeDamage(int damage)
    {
        //Para que salpique sangre a la altura del pecho cada vez que le den
        if (_blood != null)
        {
            Instantiate(_blood, transform.position + Vector3.up * 1f, transform.rotation);
        }
        //Resto vidas según reciba proyectiles
        _lives-=damage;
        //Para no tener vidas negativas
        if(_lives<0) _lives=0;
        //Voy apagando los corazones perdidos 
        UpdateLivesBar();
        //Si pierde todas las vidas muere
        if (_lives <= 0)
        {
            Die();
        }
        
    }
    
    private void UpdateLivesBar()
    {
        //La primera línea la añado yo para evitar errores al probar el juego
        //antes de poner los corazones en la UI
        if(_livesBar==null) return;
        //Recorre la barra de vidas
        for (int i=0; i<_livesBar.Length; i++)
        {
            //Si el nº de corazones es menor que las vidas que tiene,
            //lo enciende, sino, no lo apaga
            if (i<_lives) _livesBar[i].gameObject.SetActive(true);
            else _livesBar[i].gameObject.SetActive(false);
        }
    }
    
    private void Die()
    {
        Debug.Log("Player died!");
        //Si hay control de nivel, reinicia
        if(_levelController != null)
        {
            _levelController.TriggerReloadLevel();
        }
        //Si no hay control de nivel, recarga la escena actual por su cuenta
        else
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }
    }
}

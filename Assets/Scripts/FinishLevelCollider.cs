using UnityEngine;
//Para poder poner manejar escenas 
using UnityEngine.SceneManagement;

public class FinishLevelCollider : MonoBehaviour
{
    [SerializeField] private int _req_coins=5;
    //Este es el collider con Is Trigger sin marcar (Front Wall)
    [SerializeField] private Collider _blockCollider;
    [SerializeField] private LevelController _levelController;

    //Para el switch para activar y pasar de nivel
    [SerializeField] private bool _mecanismoOk=true;
    //Para que se quite la valla en cuanto desbloquea el mecanismo
    [SerializeField] private MeshRenderer _frontWallRenderer;
    [SerializeField] private Material _abierta;
    private bool _activado=false;

    public void ActivateMechanism()
    {
        _activado=true;
        Debug.Log("¡Mecanismo de la valla desbloqueado!");
        //Cambio el material de la pared al activar el mecanismo de la palanca
        if(_frontWallRenderer!=null && _abierta != null)
        {
            _frontWallRenderer.material=_abierta;
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        //Para que no afecte la bala o enemigo, solo ocurre si el jugador lo atraviesa
        if (!other.CompareTag("Player")) return;

        bool Coins=(ScoreManager.instance != null && ScoreManager.instance.score >= _req_coins);
        bool mecanismoActivado=(!_mecanismoOk || _activado);

        //Compruebo que el jugador haya conseguido todas las monedas del nivel
        if (Coins && mecanismoActivado)
        {
            //Desbloquea la pared final y le deja pasar al siguiente nivel
            if(_blockCollider!=null){
                _blockCollider.enabled=false;
            }
            //Guarda la puntuación actual en el ScoreManager, para 
            // que si se pasa de nivel, se guarde la puntuación
            //  y no se reinicie a 0
            ScoreManager.instance.SetCheckPointScore();

            //Para pasar al nivel 2 usando el LevelController
            if (_levelController!=null)
            {
                _levelController.TriggerNextLevel();
            }
            else
            {
                //Carga la siguiente escena, que es la del siguiente nivel
                //Esto está configurado en Build Profiles, donde se puede 
                // poner el orden de las escenas
                int nextSceneIndex=SceneManager.GetActiveScene().buildIndex+1;
                SceneManager.LoadScene(nextSceneIndex);
            }
        }
        //Para mostrar el mensaje de pq no pasa
        else
        {
            Debug.Log("Salida bloqueada: Recoge las " + _req_coins + " monedas y toca la palanca para poder pasar.");   
        }
    }
}

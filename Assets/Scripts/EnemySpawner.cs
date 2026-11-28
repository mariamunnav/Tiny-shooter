using UnityEngine;
//Para usar IEnumerator (para esperar un tiempo entre cada spawn)
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    //Definición de variables para el portal
    [SerializeField] private GameObject _enemyPrefab;
    // Punto de spawn, si lo vacío, usa la posición del propio portal
    [SerializeField] private Transform _spawnPoint; 
    //Aparece un enemigo cada 1 min y 30s
    [SerializeField] private float _spawnInterval = 15f;
    //Límite de enemigos en la escena
    [SerializeField] private int _maxEnemiesInScene = 5;
    //Para comprobar al jugador
    private PlayerInputController _player;

    void Start()
    {
        //Al aparecer en escena lo primero que hace es buscar al enemigo
        _player = FindAnyObjectByType<PlayerInputController>();

        //Esto es en caso de que no ponga nada en _spawnPoint en el Inspector 
        // de Unity, para que lo use
        if (_spawnPoint == null)
        {
            _spawnPoint = transform;
        }
        //Inicia el bucle de aparición
        StartCoroutine(SpawnRoutine());
    }


    IEnumerator SpawnRoutine()
    {
        //Mientras que el jugador exista (no muera)
        while (_player != null)
        {
            //Espera un tiempo determinado para aparecer 
            yield return new WaitForSeconds(_spawnInterval);
            //Si existe el jugador y enemigo
            if (_player != null && _enemyPrefab != null)
            {   
                //Cuenta la cantidad de enemigos para no crear más del max
                int currentEnemies = GameObject.FindGameObjectsWithTag("Enemy").Length;
                if (currentEnemies < _maxEnemiesInScene)
                {
                    //Crea otro enemigo en esa posición del spawn
                    Instantiate(_enemyPrefab, _spawnPoint.position, _spawnPoint.rotation);
                }
            }
        }
    }
}
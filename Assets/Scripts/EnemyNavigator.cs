using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using System.Collections;

public class EnemyNavigator : MonoBehaviour
{
    //Movimiento para la NavMesh
    //Esto era como el GPS del enemigo
    private NavMeshAgent _navMeshAgent;
    //Aquí toma referencia del jugador para perseguirlo
    private PlayerInputController _player;
    //Voy a poner q dispare cada 2 seg
    [SerializeField] private float _fireRate = 2f;
    //Indico que bala dispara y desde donde
    [SerializeField] private GameObject _rocketPrefab;
    [SerializeField] private Transform _rocketSpawnPoint;
    //Esto es para evitar que los enemigos te disparen desde el primer momento
    //Lo que hace es poner un rango de detección de distancia 25 (m)
    [SerializeField] private float _detectionRange = 25f;


    void Awake()
    {
        _navMeshAgent=GetComponent<NavMeshAgent>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Busca al jugador en la escena
        _player = FindAnyObjectByType<PlayerInputController>();
        //Comienza a disparar seguido y a perseguir al jugador
        if (_player) _navMeshAgent.SetDestination(_player.transform.position);
        StartCoroutine(FireRoutine()); 
    }

    //Para que dispare seguidamente
    IEnumerator FireRoutine()
    {   //Pongo un bucle infinito
        while (_player)
        {
            //Primero espera 2 seg, para que no comience la partida disparando
            yield return new WaitForSeconds(_fireRate);
            // Solo dispara si el jugador está dentro del rango y el enemigo sigue vivo
            if (_player && Vector3.Distance(transform.position, _player.transform.position) <= _detectionRange)
            {   
                GameObject projObj = Instantiate(_rocketPrefab, _rocketSpawnPoint.position, transform.rotation);
                RocketMover newProjectile = projObj.GetComponent<RocketMover>();
                if (newProjectile != null)
                {
                    newProjectile._isPlayerProjectile = false; // Marca la bala como enemiga para que no dañe a otros enemigos
                    newProjectile.transform.LookAt(new Vector3(_player.transform.position.x, _rocketSpawnPoint.position.y, _player.transform.position.z));
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {   
        if (!_player) return;
        if (Vector3.Distance(transform.position, _player.transform.position) <= _detectionRange)
        {
            //Va hacia el jugador
            _navMeshAgent.isStopped = false;
            _navMeshAgent.SetDestination(_player.transform.position);
            // Mira al jugador solo en horizontal para no inclinarse
            Vector3 lookPos = new Vector3(_player.transform.position.x, transform.position.y, _player.transform.position.z);
            transform.LookAt(lookPos);
        }
        else
        {
            _navMeshAgent.isStopped = true;
        }
    }
}

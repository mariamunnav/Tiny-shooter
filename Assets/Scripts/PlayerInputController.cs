using UnityEngine;
//Para controlar
using UnityEngine.InputSystem;


public class PlayerInputController : MonoBehaviour
{

    //DEFINICIÓN DE VARIABLES
    //Para mover al jugador
    private Vector2 move;
    public float directionX,directionZ;
    [SerializeField] [Range(0f,10f)] private float speed=7f;
    
    //Para saltar 
    Rigidbody rb;
    public float ThrustForce=15000f;
    //Para comprobar si se ha pulsado el espacio para saltar
    public bool jump; 

    //Para detectar el suelo (función OnTriggerEnter)
    bool isGrounded;

    //Para apuntar con el ratón y disparar
    //Si se ha pulsado el botón derecho del ratón está disparando
    bool _isAttack;
    //Guarda la posición del cursor del ratón
    Vector2 mousePos;
    //Guarda la info del impacto del rayo invisible
    RaycastHit _hitMouse;
    //Guarda el PIXEL exacto donde dispara el ratón
    Vector3 _lookAtPos;
    //Para filtrar capas que pueden chocar con el Raycast
    [SerializeField] LayerMask _clickableLayers;
    public LayerMask groundLayer;
    //Guardo el prefab del proyectil y así crea copias cada vez que dispare
    [SerializeField] GameObject _rocketPrefab;
    //Guarda datos del Transform del punto desde que dispara 
    [SerializeField] Transform _fireStartPos;
    //Tiempo minimo que pasa entre que dispara un proyectil al siguiente
    //En este caso 4 por segundo (1/4=0.25)
    [SerializeField] float _fireRate=0.25f;
    //Guardo el momento proximo para disparar, para no generar muchos 
    // y controlarlo correctamente en el Update()
    float _nextFireTime;


    //Esto es para controlar la animación de andar
    //[SerializeField] Animator animator;


    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb=GetComponent<Rigidbody>();
        //animator=FindAnyObjectByType<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        // True o false si el botón está pulsado o no.
        if (jump)
        {
            Jump();
        }
        
        Move();
        //Para orientar al jugador hacia la coordenada 3D _lookAtPos donde 
        //apunta el ratón
        RotateTowardsMouse();

        //Si el jugador está pulsando para disparar y ha pasado el tiempo 
        // entre disparos->Disparo y se va actualizando el reloj que controla
        //el tiempo entre disparos
        if (_isAttack && Time.time >= _nextFireTime)
        {
            Fire(); 
            _nextFireTime=Time.time+_fireRate;
        }

        //Esto es porque el suelo me estaba dando problemas a la hora de saltar
        // Comprueba en cada frame si hay suelo (Layer Ground) en un radio de 0.45 bajo los pies
        bool isGrounded = Physics.CheckSphere(transform.position + Vector3.up * 0.1f, 0.45f, groundLayer);
    }

    private void Move()
    {
        //Igual que el de clase
        //Guardo las direcciones para moverme en ese sentido a una velocidad determinada
        directionX = move.x;
        directionZ = move.y;
        // Space.World evita que al rotar hacia el ratón se inviertan los controles WASD / Flechas
        transform.Translate(directionX * speed * Time.deltaTime, 0, directionZ * Time.deltaTime * speed,Space.World);
    }

    //Esta función es la traducción entre teclado y acción del jugador al objeto player
    public void OnMove(InputValue value)
    {
        move=value.Get<Vector2>();

        //Para controlar la animación mientras que anda
        //bool walking=move.sqrMagnitude>0.01f;
        //Primera variable (creada en Unity->Animator->Parameters)
        //animator.SetBool("IsWalking",walking);
    }

    private void Jump()
    {
        //ThurstForce -> Fuerza relativa
        //fixedDeltaTime es igual que deltaTime pero lo usa el motor de físicas
        jump = false;
        //Esta variable bool la vamos a tratar como flag para después de saltar en 1 frame
        //que no lo haga en el frame siguiente, así va a estar saltando en cada frame 
        //Eso dispararía al jugador al infinito.
        if (!isGrounded) return;
        Debug.Log("Jumping!");
        rb.AddRelativeForce(Vector3.up * ThrustForce * Time.fixedDeltaTime);
    }
    public void OnJump(InputValue value)
    {
        jump = value.isPressed;
    }

    //Sirve para detectar si el player está tocando el suelo o no
    private void OnTriggerEnter(Collider other)
    {
        
        //Debug.Log("Ground Trigger!");
        isGrounded = true;
    }
    private void OnTriggerExit(Collider other)
    {
        isGrounded = false;
    }


    //Para que el jugador dispare un proyectil haccemos las siguientes funciones
    public void OnAttack(InputValue value)
    {
        _isAttack = value.isPressed; // True o false si el botón está pulsado o no.
    }
    public void OnMouseMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        mousePos = input; // Guardamos la posición del mouse en coordenadas de pantalla en un Vector 2D
        UpdateMousePosInWorld(); // Hay que convertir las coordenadas de pantalla (en 2D, X e Y), a coordenadas 3D (X, Y, Z) del mundo.
    }
    private void UpdateMousePosInWorld()
    {
        //Como el rayo lo disparo desde una cámara, le pido a la cámara la siguiente función
        //Recordamos que aunque tengamos varias cámaras, siempre habrá una que sea la principal
        Ray ray = Camera.main.ScreenPointToRay(mousePos);
        //No devuelve parámetros con return
        Physics.Raycast(ray, out _hitMouse, 1000, _clickableLayers);
        _lookAtPos = new Vector3(_hitMouse.point.x, this.transform.position.y, _hitMouse.point.z);
    }

    private void RotateTowardsMouse()
    {
        if(_lookAtPos != Vector3.zero)
        {
            this.transform.LookAt(_lookAtPos);
        }
    }

    private void Fire()
    {
        //Para prevenir en caso de que haya error en escena al crear nuevos proyectiles
        if(_rocketPrefab==null && _fireStartPos==null) return;

        RocketMover newProjectile = Instantiate(_rocketPrefab, _fireStartPos.position, this.transform.rotation).GetComponent<RocketMover>();
        //Lo mismo que antes
        if (newProjectile != null)
        {
            // Apunta a la misma altura Y que _fireStartPos para que la bala vuele en línea recta sin caerse
            Vector3 targetAtFireHeight = new Vector3(_lookAtPos.x, _fireStartPos.position.y, _lookAtPos.z);
            
            newProjectile.transform.LookAt(_lookAtPos); 
        }
    }

    // Gizmo : Ayuda visual en la ventana Scene para comprobar donde
    //apunta el personaje sin que el jugador lo vea
    private void OnDrawGizmos()
    {
        //Color del dibujo
        Gizmos.color = Color.aquamarine;
        //Si tiene punto de origen de disparo
        if (_fireStartPos)
        {
            //Dibuja línea entre origen de disparo y donde está apuntando
            Gizmos.DrawLine(_fireStartPos.position, _lookAtPos);
        }
        //Esto es para dibujar el puntito en donde apunta
        Gizmos.DrawWireSphere(_lookAtPos, 0.10f);
    }
}


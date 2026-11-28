using UnityEngine;

public class RodilloMovement : MonoBehaviour
{
    [SerializeField] private float amplitude = 3f;
    [SerializeField] private float final_frequency = 2f;
    //Por cambiar los ejes
    [SerializeField] private Vector3 moveAxis = new Vector3(1, 0, 0); 
    private Vector3 startPos;

    // Start se ejecuta una sola vez al inicio
    void Start()
    {
        startPos = transform.localPosition;
        if (moveAxis != Vector3.zero)
        {
            moveAxis.Normalize();
        }
    }

    // Update se ejecuta en cada frame para mover el rodillo
    void Update()
    {
        float offset = Mathf.Sin(Time.time * final_frequency) * amplitude;
        transform.localPosition = startPos + moveAxis * offset;
    }

    // Gizmo para ver en Scene como es el movimiento de los troncos
    private void OnDrawGizmos()
    {
        Vector3 origin = Application.isPlaying ? startPos : transform.localPosition;
        Vector3 dir = moveAxis != Vector3.zero ? moveAxis.normalized : Vector3.right;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(origin - dir * amplitude, origin + dir * amplitude);
        Gizmos.DrawWireSphere(origin - dir * amplitude, 0.2f);
        Gizmos.DrawWireSphere(origin + dir * amplitude, 0.2f);
    }
}
using UnityEngine;

public class CanvasRotationController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Da igual que mi enemigo rote, que si la cámara gira, mi barra
        //de vida del enemigo va a rotar también
        this.transform.rotation = Camera.main.transform.rotation;  
    }
}

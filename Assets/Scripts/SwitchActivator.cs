using Unity.VisualScripting;
using UnityEngine;

public class SwitchActivator : MonoBehaviour
{
    //Definición de variables
    //Para controlar los niveles
    [SerializeField] private FinishLevelCollider _switch;
    //Para la esfera que cambia de color según la hayas activado (tocándola)
    [SerializeField] private Renderer _luzRenderer;
    [SerializeField] private Color _activeColor=Color.green;
    private bool _activated=false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        //Si el jugador la ha tocado
        if(_activated) return;
        if (other.CompareTag("Player"))
        {
            //Cambio el bool a activado
            _activated=true;
            if (_switch != null)
            {
                //Activo el mecanismo
                _switch.ActivateMechanism();
            }
            if (_luzRenderer!=null)
            {
                //pongo la luz en verde
                _luzRenderer.material.color = _activeColor;
            }
        }
    }
}

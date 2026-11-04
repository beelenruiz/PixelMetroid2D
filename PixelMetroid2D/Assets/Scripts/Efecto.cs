using NUnit.Framework;
using UnityEngine;

public class Efecto : MonoBehaviour
{
    [SerializeField, UnityEngine.Range(0f, 1f)] private float factorHorizantal = 0.6f;

    [SerializeField] private Transform camara;
    private Vector3 ultimaPosicionCamara;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (camara == null && Camera.main != null)
            camara = Camera.main.transform;

        if (camara == null)
        {
            // asigna camara
            enabled = false;
            return;
        }

        ultimaPosicionCamara = camara.position;
    }

    private void LateUpdate()
    {
        // se ejecuta despues de todos los updates de todos los objetos de la escena, una vez por fotograma
        // necesito tener informacion cuando ya se ha resfrecado la escena
        Vector3 cambioCamara = camara.position - ultimaPosicionCamara;

        transform.position += new Vector3(cambioCamara.x * factorHorizantal, cambioCamara.y, 0f);

        ultimaPosicionCamara = camara.position;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

using UnityEngine;

public class ControlJugadorInputSystemOld : MonoBehaviour
{
    // public se puede cambiar en tiempo de diseño private solo aqui
    public float velocidad;

    private Rigidbody2D fisica;
    private float entradaX;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // obtengo el componente Rigidbody del player para modificar su linearVelocity
        fisica = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        // sabemos si el jugador ha pulsado a o d
        entradaX = Input.GetAxis("Horizontal");

        if (fisica != null)
        {
            fisica.linearVelocity = new Vector2(entradaX * velocidad, fisica.linearVelocity.y);
        }
        else
            Debug.LogError("El GameObject no tiene asignado un componente RigidBody2D que es necesario para moverlo");
    }


    //Update is called once per frame
    //void Update()
    //{
    //    Vector2 position = transform.position;
    //    position.x = position.x + 0.1f;
    //    transform.position = position;
    //}
}

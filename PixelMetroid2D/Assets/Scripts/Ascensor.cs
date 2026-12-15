using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Ascensor : MonoBehaviour
{
    [Header("Paradas")]
    [SerializeField] private Transform[] paradas;
    [SerializeField, Min(0f)] private float velocidad = 2f;
    [SerializeField, Min(0f)] private float segundosEspera = 2f;

    [Header("Activación")]
    [SerializeField] private bool esperarJugador = false;

    private Rigidbody2D fisica;
    private int paradaActual = 0;
    private int direccion = 1; // 1 = hacia la siguiente parada, -1 = hacia la anterior
    private bool enMovimiento = false;
    private bool jugadorEncima = false;
    private float tiempoLlegada;
    private float tolerancia = 0.01f;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        if (paradas == null || paradas.Length < 2)
        {
            Debug.LogError("Asigna al menos dos paradas al ascensor", this);
            enabled = false;
            return;
        }

        // Empezar exactamente en la primera parada
        transform.position = paradas[0].position;
        fisica.position = (Vector2)paradas[0].position;

        paradaActual = 0;
        direccion = 1;
        enMovimiento = false;
        tiempoLlegada = Time.time;
    }

    private void FixedUpdate()
    {
        if (!enMovimiento) // se espera
        {
            if (PuedeSalir())
            {
                SiguienteParada();
                enMovimiento = true;
            }
            return;
        }

        Vector2 destino = (Vector2)paradas[paradaActual].position;
        if (Vector2.Distance(fisica.position, destino) <= tolerancia)
        {
            enMovimiento = false;
            tiempoLlegada = Time.time;
            return;
        }

        Vector2 siguiente = Vector2.MoveTowards(fisica.position, destino, velocidad * Time.fixedDeltaTime);
        fisica.MovePosition(siguiente);
    }

    private bool PuedeSalir()
    {
        bool esperaCumplida = Time.time - tiempoLlegada >= segundosEspera;
        if (esperarJugador)
        {
            return esperaCumplida && jugadorEncima;
        }

        return esperaCumplida;
    }

    private void SiguienteParada()
    {
        if (paradaActual + direccion >= paradas.Length || paradaActual + direccion < 0)
        {
            direccion = -direccion;
        }

        paradaActual += direccion;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            jugadorEncima = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            jugadorEncima = false;
        }
    }

    private void OnDrawGizmos()
    {
        if (paradas == null) return;

        Gizmos.color = Color.cyan;
        for (int i = 0; i < paradas.Length - 1; i++)
        {
            if (paradas[i] != null && paradas[i + 1] != null)
            {
                Gizmos.DrawLine(paradas[i].position, paradas[i + 1].position);
            }
        }
    }
}
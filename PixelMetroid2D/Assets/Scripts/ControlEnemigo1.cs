using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ControlEnemigo1 : MonoBehaviour
{
    // ----------------------------------------------------------------------------
    [Header("Movimiento")]
    public float velocidad = 2f;
    public Vector2 posicionFinal;
    private Vector2 posicionInicial;
    private Vector2 posicionObjetivo;
    private bool movimientoHaciaArriba = true; // se puede inicializar en start

    // ----------------------------------------------------------------------------
    [Header("Tiempo de vigilancia")]
    public float tiempoVigilancia = 2f;
    private float temporizador = 0f;
    private bool vigilando = false;
    private bool primeraMirada = true;


    // tolerancia: margen de error
    [SerializeField] private float tolerancia = 0.1f;

    private Rigidbody2D fisica;
    private SpriteRenderer renderizador;

    // controlo entre animacion andando y parado
    private Animator animador;


    private void Awake()
    {
        // inicializamos componentes
        fisica = GetComponent<Rigidbody2D>();
        renderizador = GetComponentInChildren<SpriteRenderer>();
        animador = GetComponentInChildren<Animator>();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        posicionInicial = fisica.position;
    }


    private void FixedUpdate()
    {
        if (velocidad <= 0) return;

        // si esta vigilando
        if (vigilando)
        {
            // contamos el tiempo
            temporizador -= Time.fixedDeltaTime;

            if (temporizador <= 0)
            {
                if (primeraMirada)
                {
                    // cambiamos hacia dónde mira
                    primeraMirada = false;
                    temporizador = tiempoVigilancia / 2f;

                    renderizador.flipX = !renderizador.flipX;
                }
                else
                {
                    // termina la vigilancia
                    vigilando = false;
                    // pongo la animación andando
                    animador.SetBool("vigilando", false);
                }
            }
            return;
        }

        posicionObjetivo = movimientoHaciaArriba ? posicionFinal : posicionInicial;
        
        if (Vector2.Distance(fisica.position, posicionObjetivo) <= tolerancia)
        {
            // cambio de dirección
            movimientoHaciaArriba = !movimientoHaciaArriba;

            // activo vigilancia
            vigilando = true;
            primeraMirada = true;
            temporizador = tiempoVigilancia;
            // pongo la animación de parado
            animador.SetBool("vigilando", true);

            // primera mirada hacia el lado contrario
            if (renderizador != null)
                renderizador.flipX = !renderizador.flipX;

            return;
        }

        fisica.MovePosition(Vector2.MoveTowards(fisica.position, posicionObjetivo, velocidad * Time.deltaTime));

        OrientarSprite();
    }

    private void OrientarSprite()
    {
        if (renderizador == null)
            return;

        float direccionX = posicionObjetivo.x - fisica.position.x;

        if (direccionX < 0.01f)
            renderizador.flipX = false;
        else if (direccionX > -0.01f)
            renderizador.flipX = true;
    }
}

using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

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

    // ----------------------------------------------------------------------------
    [Header("Muerte")]
    public float fuerzaRebote = 7f;
    [SerializeField] private float margenPisoton = 0.15f;
    private bool muerto;
    [SerializeField] private float duracionMuerte = 0.4f;
    [SerializeField] private Color colorMuerte = Color.red;
    [SerializeField] private int puntosAlMatar = 50;


    // tolerancia: margen de error
    [SerializeField] private float tolerancia = 0.1f;

    private Rigidbody2D fisica;
    private SpriteRenderer renderizador;

    // controlo entre animacion andando y parado
    private Animator animador;

    // si el jugador choca con el usuario por arriba muere
    private Collider2D colliderEnemigo;


    private void Awake()
    {
        // inicializamos componentes
        fisica = GetComponent<Rigidbody2D>();
        renderizador = GetComponentInChildren<SpriteRenderer>();
        animador = GetComponentInChildren<Animator>();
        colliderEnemigo = GetComponent<Collider2D>();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        posicionInicial = fisica.position;
    }


    private void FixedUpdate()
    {
        if (muerto) return;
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


    private void OnCollisionEnter2D(Collision2D collision) => ProcesarContacto(collision);
    private void OnCollisionStay2D(Collision2D collision) => ProcesarContacto(collision);

    private void ProcesarContacto(Collision2D collision)
    {
        if (muerto) return;
        if (!collision.gameObject.CompareTag("Player")) return;
        if (!collision.gameObject.TryGetComponent(out MovimientoJugador jugador)) return;

        Rigidbody2D rbJugador = collision.rigidbody;

        float piesJugador = collision.collider.bounds.min.y;
        float cabezaEnemigo = colliderEnemigo.bounds.max.y;

        ContactPoint2D contacto = collision.GetContact(0);

        // golpe vertical: la normal apunta (casi) arriba o abajo, no a los lados
        bool contactoVertical = Mathf.Abs(contacto.normal.y) > 0.7f;

        // el jugador está más arriba que el enemigo
        bool jugadorEncima = collision.collider.bounds.center.y > colliderEnemigo.bounds.center.y;

        bool desdeArriba = contactoVertical && jugadorEncima && rbJugador.linearVelocity.y <= 0.1f;

        if (desdeArriba)
        {
            muerto = true;
            jugador.IncrementarPuntos(puntosAlMatar);
            rbJugador.linearVelocity = new Vector2(rbJugador.linearVelocity.x, fuerzaRebote);
            StartCoroutine(MorirConEfecto());
        }
        else if (jugador.EsVulnerable)
        {
            jugador.ReaparecerJugador();
            jugador.QuitarVidas();
        }
    }


    private IEnumerator MorirConEfecto()
    {
        // el enemigo deja de moverse, de dañar y de colisionar
        colliderEnemigo.enabled = false;
        if (animador != null) animador.enabled = false;

        Transform visual = renderizador.transform;
        Vector3 escalaInicial = visual.localScale;
        Vector3 posicionInicial = visual.position;
        float altura = renderizador.bounds.size.y;
        Color colorInicial = renderizador.color;
        Color colorFinal = new Color(colorMuerte.r, colorMuerte.g, colorMuerte.b, 0f);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duracionMuerte;
            float k = Mathf.Clamp01(t);

            // se aplasta hacia abajo y se ensancha un poco
            float factorY = Mathf.Lerp(1f, 0.2f, k);
            visual.localScale = new Vector3(
                escalaInicial.x * Mathf.Lerp(1f, 1.3f, k),
                escalaInicial.y * factorY,
                escalaInicial.z);

            // mantiene los "pies" en el suelo mientras se aplasta
            visual.position = posicionInicial + Vector3.down * altura * (1f - factorY) * 0.5f;

            // pasa a rojo y se vuelve transparente
            renderizador.color = Color.Lerp(colorInicial, colorFinal, k);

            yield return null;
        }

        Destroy(gameObject);
    }
}

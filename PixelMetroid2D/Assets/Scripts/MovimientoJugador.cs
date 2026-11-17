using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

// lo añade solo
[RequireComponent (typeof(Rigidbody2D))]
public class MovimientoJugador : MonoBehaviour
{

    // lo movemos a traves de su propiedad linear velocity
    [Header("Movimiento")]
    public float velocity;

    [SerializeField] private InputActionReference accionMover;

    [Header("Salto")]
    [SerializeField] private InputActionReference accionSaltar;
    public float fuerzaImpulso = 5f;
    [SerializeField] private LayerMask capaSuelo;

    [Header("Reparicion")]
    [SerializeField] private Transform spawnPoint;

    private Rigidbody2D fisica;
    private SpriteRenderer renderizador;
    private Animator animador;
    private Vector2 entradaX;
    private bool saltoPendiente;
    private bool estaTocandoSuelo;
    private float longitudRaycast = 1.6f;

    [Header("Puntuacion")]
    [SerializeField] private int puntuacion;

    [Header("Salud")]
    [SerializeField] private int vidas = 3;
    public int Vidas => vidas;
    private Color colorOriginal;
    private bool vulnerable = true;
    [SerializeField, Min(0.01f)] private float segundosVulnerable = 1f;

    [Header("Tiempo")]
    [SerializeField, Min(1)] private int tiempoLimiteNivel = 100;
    [SerializeField] private int tiempoLimite;
    private float tiempoInicio;
    private float tiempoReal;

    [Header("Canvas")]
    [SerializeField] private Canvas canvasInterfaz;
    private ControlHUD hud;


    // se ejecuta antes que start
    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();

        renderizador = GetComponent<SpriteRenderer>();

        animador = GetComponent<Animator>();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (renderizador != null)
            colorOriginal = renderizador.color;
        else
            Debug.LogError("El jugador no tiene asignado el objeto Sprite Renderer.");

        tiempoInicio = Time.time;

        InicializaHud();
    }


    // Update is called once per frame
    void Update()
    {
        entradaX = accionMover.action.ReadValue<Vector2>();

        ComprobarFinJuegoTiempo();

        SaltoJugador();

        AnimarJugador();
    }


    private void InicializaHud()
    {
        if (canvasInterfaz != null)
            hud = canvasInterfaz.GetComponent<ControlHUD>();
        else
            Debug.LogError("Asigna el objeto Canvas con el componente ControlHUD al atributo Canvas del Jugador.");

        if (hud != null)
        {
            hud.SetVidas(vidas);
            hud.SetTiempo(tiempoLimiteNivel);
        }
        else
            Debug.LogError("Asigna el objeto Canvas con el componente ControlHUD al atributo Canvas del Jugador.");
    }

    private void ComprobarFinJuegoTiempo()
    {
        tiempoReal = Time.time - tiempoInicio;
        tiempoLimite = Mathf.FloorToInt(tiempoReal);

        int segundosRestantes = Mathf.CeilToInt(tiempoLimiteNivel - tiempoReal);
        hud.SetTiempo(segundosRestantes);

        hud.SetPowerUp(GameObject.FindGameObjectsWithTag("PowerUp").Length);

        if (tiempoLimite >= tiempoLimiteNivel)
        {
            FinJuego();
            return;
        }
    }

    private void SaltoJugador()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, longitudRaycast, capaSuelo);

        estaTocandoSuelo = hit.collider != null;

        Color colorRayo = estaTocandoSuelo ? Color.green : Color.red;

        //dibujar el rayo desde la posicion del jugador hacia abajo 1 unidad
        Debug.DrawRay(transform.position, Vector2.down * longitudRaycast, colorRayo);

        if (accionSaltar.action.WasPressedThisFrame() && estaTocandoSuelo)
        {
            saltoPendiente = true;
        }
    }

    private void AnimarJugador()
    {
        if (animador == null)
            return;

        if (!estaTocandoSuelo)
            animador.Play("JugadorSaltando");
        else if (Mathf.Abs(fisica.linearVelocity.x) > 0)
            animador.Play("JugadorCorriendo");
        else
            animador.Play("JugadorParado");
    }

    private void OnEnable()
    {
        if ((accionMover == null) || (accionMover.action == null))
        {
            Debug.LogError("Asigna mapa de accion Jugador/Mover en Accion Mover");
            enabled = false;
            return;
        }

        accionMover.action.Enable();


        if (accionSaltar == null || accionSaltar.action == null)
        {
            Debug.Log("Asigna mapa de acción Player/Saltar en Acción saltar");
            enabled = false;
            return;
        }

        accionSaltar.action.Enable();
    }

    private void OnDisable()
    {
        if ((accionMover != null) || (accionMover.action != null))
        {
            accionMover.action.Disable();
        }

        if (accionSaltar != null && accionSaltar.action != null)
        {
            accionSaltar.action.Disable();
        }
    }

    private void FixedUpdate()
    {
        MoverJugador();

        OrientarSprite();
    }

    private void MoverJugador()
    {
        fisica.linearVelocity = new Vector2(entradaX.x * velocity, fisica.linearVelocity.y);

        if (saltoPendiente)
        {
            fisica.AddForce(Vector2.up * fuerzaImpulso, ForceMode2D.Impulse);
        }

        saltoPendiente = false;
    }

    private void OrientarSprite()
    {
        if (renderizador == null)
            return;

        if (fisica.linearVelocity.x > 0)
            renderizador.flipX = false;
        else if (fisica.linearVelocity.x < 0)
            renderizador.flipX = true;
    }

    public void ReaparecerJugador()
    {
        if (spawnPoint == null)
        {
            Debug.Log("Asigna un SpawnPoint al objeto jugador", this);
            enabled = false;
            return;
        }


        fisica.position = (Vector2)spawnPoint.position;
        fisica.linearVelocity = Vector2.zero;
    }

    public void IncrementarPuntos(int cantidad)
    {
        if (cantidad <= 0) return;

        puntuacion += cantidad;
    }

    public void QuitarVidas()
    {
        vulnerable = false;
        vidas--;

        hud.SetVidas(vidas);

        if (renderizador != null)
        {
            renderizador.color = Color.blue;
        }

        if (vidas <= 0)
        {
            FinJuego();
            return;
        }

        Invoke(nameof(HacerVulnerable), segundosVulnerable);
    }

    private void HacerVulnerable()
    {
        if (renderizador != null) renderizador.color = colorOriginal;
        vulnerable = true;
    }

    private void FinJuego()
    {
        Debug.Log("Juego finalizado.");
        gameObject.SetActive(false);
    }
}

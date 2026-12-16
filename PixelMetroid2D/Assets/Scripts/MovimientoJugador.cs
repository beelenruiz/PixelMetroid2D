using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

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


    [Header("Doble salto (llave)")]
    private bool dobleSaltoActivo = false;
    private bool saltoExtraDisponible = false;
    private float finDobleSalto;
    [SerializeField] private Color colorDobleSalto = Color.purple;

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
    public bool EsVulnerable => vulnerable;
    private Color colorOriginal;
    private bool vulnerable = true;
    [SerializeField, Min(0.01f)] private float segundosVulnerable = 1f;

    [Header("Tiempo")]
    [SerializeField, Min(1)] private int tiempoLimiteNivel = 100;
    [SerializeField] private int tiempoEmpleado;
    private float tiempoInicio;
    private float tiempoReal;

    [Header("Canvas")]
    [SerializeField] private Canvas canvasInterfaz;
    private ControlHUD hud;

    private ControlDatosJuego controlDatosJuego;

    [Header("Audio")]
    [SerializeField] private AudioClip saltoSonido;
    [SerializeField] private AudioClip vidasSonido;
    private AudioSource efectoSonido;


    // se ejecuta antes que start
    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();

        renderizador = GetComponent<SpriteRenderer>();

        animador = GetComponent<Animator>();

        efectoSonido = GetComponent<AudioSource>();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (renderizador != null)
            colorOriginal = renderizador.color;
        else
            Debug.LogError("El jugador no tiene asignado el objeto Sprite Renderer.");

        tiempoInicio = Time.time;

        controlDatosJuego = ControlDatosJuego.Instancia;
        if (controlDatosJuego == null)
            Debug.LogError("Añade Datos Juego al nivel");
        else
            controlDatosJuego.ReiniciarPartida();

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
        tiempoEmpleado = Mathf.FloorToInt(tiempoReal);

        int segundosRestantes = Mathf.CeilToInt(tiempoLimiteNivel - tiempoReal);
        hud.SetTiempo(segundosRestantes);

        hud.SetPowerUp(GameObject.FindGameObjectsWithTag("PowerUp").Length);

        if (tiempoEmpleado >= tiempoLimiteNivel)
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

        if (dobleSaltoActivo && Time.time >= finDobleSalto)
        {
            dobleSaltoActivo = false;
            if (renderizador != null && vulnerable) renderizador.color = colorOriginal;
        }

        if (estaTocandoSuelo)
        {
            saltoExtraDisponible = true;
        }

        if (accionSaltar.action.WasPressedThisFrame())
        {
            if (estaTocandoSuelo)
            {
                saltoPendiente = true;
            }
            else if (dobleSaltoActivo && saltoExtraDisponible)
            {
                saltoPendiente = true;
                saltoExtraDisponible = false;
            }
        }
    }

    public void DobleSalto(float segundos)
    {
        dobleSaltoActivo = true;
        finDobleSalto = Time.time + segundos;

        if (renderizador != null) renderizador.color = colorDobleSalto;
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

            if (saltoSonido != null)
                efectoSonido.PlayOneShot(saltoSonido);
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

        if (vidasSonido != null)
            efectoSonido.PlayOneShot(vidasSonido);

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
        if (controlDatosJuego == null)
        {
            Debug.LogError("Falta el objeto Contro Datos Juego para poder guardar el resultado de la partida.", this);
            return;
        }

        controlDatosJuego.GuardarResultado(false, 0);
        SceneManager.LoadScene("FinNivel");
    }

    public void Victoria()
    {
        puntuacion += vidas * 100 + Mathf.Max(0, tiempoLimiteNivel - tiempoEmpleado);

        saltoPendiente = false;
        fisica.linearVelocity = Vector2.zero;

        controlDatosJuego.GuardarResultado(true, puntuacion);

        SceneManager.LoadScene("FinNivel");
    }
}

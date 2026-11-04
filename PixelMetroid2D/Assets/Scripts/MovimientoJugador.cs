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
        
    }


    // Update is called once per frame
    void Update()
    {
        entradaX = accionMover.action.ReadValue<Vector2>();

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, longitudRaycast, capaSuelo);

        estaTocandoSuelo = hit.collider != null;

        Color colorRayo = estaTocandoSuelo ? Color.green : Color.red;

        //dibujar el rayo desde la posicion del jugador hacia abajo 1 unidad
        Debug.DrawRay(transform.position, Vector2.down * longitudRaycast, colorRayo);

        if (accionSaltar.action.WasPressedThisFrame() && estaTocandoSuelo)
        {
            saltoPendiente = true;
        }

        AnimarJugador();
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
        fisica.linearVelocity = new Vector2(entradaX.x * velocity, fisica.linearVelocity.y);

        if (saltoPendiente)
        {
            fisica.AddForce(Vector2.up * fuerzaImpulso, ForceMode2D.Impulse);
        }

        saltoPendiente = false;

        OrientarSprite();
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
}

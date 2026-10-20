using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class MovimientoJugadorSaltoMetodo2 : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocity;

    [SerializeField] private InputActionReference accionMover;

    [Header("Salto")]
    [SerializeField] private InputActionReference accionSaltar;

    public float fuerzaImpulso = 5f; // fuerza aplicada al saltar

    // dibujamos una esfera para saber si esta tocando el suelo
    [Header("Chequeo de Suelo")]
    [SerializeField] private float groundDistance = 0.2f; // radio de la esfera
    [SerializeField] private Transform esferaPies; // objeto vacio en los pies
    [SerializeField] private LayerMask capaSuelo;


    private Rigidbody2D fisica;
    private Vector2 entradaMovimiento;
    private bool estaTocandoSuelo;
    private bool saltoPendiente;

    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        entradaMovimiento = accionMover.action.ReadValue<Vector2>();

        //ahora dibujamos un circulo
        estaTocandoSuelo = Physics2D.OverlapCircle(esferaPies.position, groundDistance, capaSuelo);

        if (accionSaltar.action.WasPerformedThisFrame() && estaTocandoSuelo)
        {
            saltoPendiente = true;
        }
    }


    private void FixedUpdate()
    {
        fisica.linearVelocity = new Vector2(entradaMovimiento.x * velocity, fisica.linearVelocity.y);

        // tratamos el salto
        if (saltoPendiente)
        {
            fisica.AddForce(Vector2.up * fuerzaImpulso, ForceMode2D.Impulse);
        }
        saltoPendiente = false;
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


    private void OnDrawGizmosSelected()
    {
        if (esferaPies != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(esferaPies.position, groundDistance);
        }
    }

}

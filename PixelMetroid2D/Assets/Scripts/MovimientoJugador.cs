using UnityEngine;
using UnityEngine.InputSystem;

// lo añade solo
[RequireComponent (typeof(Rigidbody2D))]
public class MovimientoJugador : MonoBehaviour
{
    // lo movemos a traves de su propiedad linear velocity
    public float velocity;
    private Rigidbody2D fisica;
    [SerializeField]private InputActionReference accionMover;
    private Vector2 entradaX;

    // se ejecuta antes que start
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
        entradaX = accionMover.action.ReadValue<Vector2>();
    }

    private void OnEnable()
    {
        if ((accionMover == null) || (accionMover.action == null))
        {
            Debug.LogError("Asigna mapa de accion Jugador/Mover en Accioni Mover");
            enabled = false;
            return;
        }

        accionMover.action.Enable();
    }

    private void OnDisable()
    {
        if ((accionMover != null) || (accionMover.action != null))
        {
            accionMover.action.Disable();
        }
    }

    private void FixedUpdate()
    {
        fisica.linearVelocity = new Vector2(entradaX.x * velocity, fisica.linearVelocity.y);
    }
}

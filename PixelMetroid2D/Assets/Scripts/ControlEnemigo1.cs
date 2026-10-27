using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class ControlEnemigo1 : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 2f;
    public Vector2 posicionFinal;
    private Vector2 posicionInicial;
    private Vector2 posicionObjetivo;
    private bool movimientoHaciaArriba = true; // se puede inicializar en start

    // tolerancia: margen de error
    [SerializeField] private float tolerancia = 0.1f;

    private Rigidbody2D fisica;
    private SpriteRenderer renderizador;

    private void Awake()
    {
        // inicializamos componentes
        fisica = GetComponent<Rigidbody2D>();

        renderizador = GetComponentInChildren<SpriteRenderer>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        posicionInicial = fisica.position;
    }

    // Update is called once per frame
    // void Update()
    // {
        // sobra
    // }

    private void FixedUpdate()
    {
        if (velocidad <= 0) return;

        posicionObjetivo = movimientoHaciaArriba ? posicionFinal : posicionInicial;
        
        if (Vector2.Distance(fisica.position, posicionObjetivo) <= tolerancia)
        {
            movimientoHaciaArriba = !movimientoHaciaArriba;
            posicionObjetivo = movimientoHaciaArriba ? posicionFinal : posicionInicial;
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

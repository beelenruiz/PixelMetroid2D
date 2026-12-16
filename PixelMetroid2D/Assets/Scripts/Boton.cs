using UnityEngine;

public class Boton : MonoBehaviour
{
    [Header("Plataforma")]
    [SerializeField] private PlataformaOculta plataforma;
    [SerializeField] private Sprite spritePulsado;

    private SpriteRenderer renderizador;
    private bool pulsado;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void Awake()
    {
        renderizador = GetComponentInChildren<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (pulsado) return;
        if (!otro.CompareTag("Player")) return;

        pulsado = true;

        plataforma.Mostrar(true);
        renderizador.sprite = spritePulsado;
    }
}

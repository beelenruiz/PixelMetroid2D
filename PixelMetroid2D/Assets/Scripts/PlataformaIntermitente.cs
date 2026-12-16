using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapTemporal : MonoBehaviour
{
    private enum Fase { Visible, Aviso, Oculta }

    [Header("Tiempos")]
    [SerializeField, Min(0.1f)] private float tiempoVisible = 10f;
    [SerializeField, Min(0.1f)] private float tiempoOculta = 4f;

    [Header("Aviso (parpadeo antes de desaparecer)")]
    [SerializeField, Min(0f)] private float tiempoAviso = 0.6f;
    [SerializeField, Min(1f)] private float parpadeosPorSegundo = 6f;
    [SerializeField, Range(0f, 1f)] private float alfaParpadeo = 0.3f;

    private Fase fase;
    private float temporizador;
    private Tilemap tilemap;
    private TilemapRenderer render;
    private Collider2D[] colisiones;

    private void Awake()
    {
        tilemap = GetComponent<Tilemap>();
        render = GetComponent<TilemapRenderer>();
        colisiones = GetComponents<Collider2D>();
    }

    private void OnEnable()
    {
        fase = Fase.Visible;
        Mostrar(true);
    }

    private void Update()
    {
        // cuenta atras de la fase actual
        temporizador -= Time.deltaTime;

        switch (fase)
        {
            case Fase.Visible:
                if (temporizador <= 0f)
                {
                    fase = Fase.Aviso;
                    temporizador = tiempoAviso;
                }
                break;

            case Fase.Aviso:
                bool bajo = Mathf.FloorToInt(Time.time * parpadeosPorSegundo * 2f) % 2 == 0;
                PonerAlfa(bajo ? alfaParpadeo : 1f);

                if (temporizador <= 0f)
                {
                    fase = Fase.Oculta;
                    temporizador = tiempoOculta;
                    Mostrar(false);
                }
                break;

            case Fase.Oculta:
                if (temporizador <= 0f)
                {
                    fase = Fase.Visible;
                    temporizador = Mathf.Max(0f, tiempoVisible - tiempoAviso);
                    Mostrar(true);
                }
                break;
        }
    }

    private void Mostrar(bool visible)
    {
        // muestra u oculta la plataforma 
        render.enabled = visible;  // dibujo
        foreach (Collider2D c in colisiones) c.enabled = visible;  // colision
        if (visible) PonerAlfa(1f);
    }

    private void PonerAlfa(float alfa)
    {
        // cambia la transparencia
        Color c = tilemap.color;
        c.a = alfa;
        tilemap.color = c;
    }
}
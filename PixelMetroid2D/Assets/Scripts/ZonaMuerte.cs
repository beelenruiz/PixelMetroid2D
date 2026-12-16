using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class ZonaMuerte : MonoBehaviour
{
    private void Reset()
    {
        // deja el collider como trigger automáticamente
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D otro)
    {
        if (!otro.CompareTag("Player")) return;

        if (otro.TryGetComponent(out MovimientoJugador jugador))
            jugador.ReaparecerJugador();
            jugador.QuitarVidas();
    }
}

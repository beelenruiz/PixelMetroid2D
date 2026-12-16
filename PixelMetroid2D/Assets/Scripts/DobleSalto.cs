using UnityEngine;

public class DobleSalto : MonoBehaviour
{
    [SerializeField, Min(1f)] private float segundosDobleSalto = 8f;
    [SerializeField] private AudioClip recogerSonido;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (collision.gameObject.TryGetComponent(out MovimientoJugador jugador))
        {
            jugador.DobleSalto(segundosDobleSalto);

            AudioSource audioJugador = jugador.GetComponent<AudioSource>();
            if (recogerSonido != null && audioJugador != null) audioJugador.PlayOneShot(recogerSonido);

            Destroy(gameObject);
        }
    }
}

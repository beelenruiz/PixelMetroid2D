using UnityEngine;

public class PlataformaOculta : MonoBehaviour
{
    private Collider2D[] colliders;
    private Renderer[] dibujos;

    private void Awake()
    {
        colliders = GetComponentsInChildren<Collider2D>(true);
        dibujos = GetComponentsInChildren<Renderer>(true);

        Mostrar(false);
    }

    public void Mostrar(bool visible)
    {
        foreach (Collider2D c in colliders) c.enabled = visible;
        foreach (Renderer r in dibujos) r.enabled = visible;
    }
}

using TMPro;
using UnityEngine;

public class ControlHUD : MonoBehaviour
{
    public TMP_Text vidas;
    public TMP_Text powerUp;
    public TMP_Text tiempo;

    private void Awake()
    {
        if (vidas == null || powerUp == null || tiempo == null)
            Debug.LogError("Asigna los textos TMP del HUD al componente ControlHUD.");
    }


    public void SetVidas(int cantidad)
    {
        if (vidas != null) vidas.text = "vidas: " + cantidad;
    }

    public void SetPowerUp(int cantidad)
    {
        if (powerUp != null) powerUp.text = "objetivos: " + cantidad;
    }

    public void SetTiempo(int segundosRestantes)
    {
        if (tiempo == null) return;

        int minutos = segundosRestantes / 60;
        int segundos = segundosRestantes % 60;

        tiempo.text = minutos.ToString("00") + ":" + segundos.ToString("00");
    }
}

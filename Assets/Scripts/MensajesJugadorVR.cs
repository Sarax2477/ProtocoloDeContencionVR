
using UnityEngine;
using TMPro;
using System.Collections;

public class MensajesJugadorVR : MonoBehaviour
{
    [Header("Texto del mensaje")]
    public TextMeshProUGUI textoMensaje;

    [Header("Duracion")]
    public float duracionPorDefecto = 5f;

    [Header("Animacion")]
    public CanvasGroup canvasGroup;
    public float duracionFade = 0.25f;

    private Coroutine rutinaMensaje;

    void Start()
    {
        OcultarMensaje();
    }

    public void MostrarMensaje(string mensaje)
    {
        MostrarMensaje(mensaje, duracionPorDefecto);
    }

    public void MostrarMensaje(string mensaje, float duracion)
    {
        if (textoMensaje == null)
            return;

        if (rutinaMensaje != null)
            StopCoroutine(rutinaMensaje);

        textoMensaje.text = mensaje;

        rutinaMensaje = StartCoroutine(
            MostrarTemporalmente(duracion)
        );
    }

    IEnumerator MostrarTemporalmente(float duracion)
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.gameObject.SetActive(true);
        }

        textoMensaje.gameObject.SetActive(true);

        // Aparicion suave.
        float tiempo = 0f;

        while (tiempo < duracionFade)
        {
            tiempo += Time.deltaTime;

            if (canvasGroup != null)
                canvasGroup.alpha = tiempo / duracionFade;

            yield return null;
        }

        if (canvasGroup != null)
            canvasGroup.alpha = 1f;

        // Mantener el mensaje visible.
        yield return new WaitForSeconds(duracion);

        // Desaparicion suave.
        tiempo = 0f;

        while (tiempo < duracionFade)
        {
            tiempo += Time.deltaTime;

            if (canvasGroup != null)
                canvasGroup.alpha = 1f - (tiempo / duracionFade);

            yield return null;
        }

        OcultarMensaje();
        rutinaMensaje = null;
    }

    void OcultarMensaje()
    {
        if (canvasGroup != null)
            canvasGroup.alpha = 0f;

        if (textoMensaje != null)
            textoMensaje.gameObject.SetActive(false);
    }
}

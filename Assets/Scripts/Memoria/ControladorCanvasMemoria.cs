
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ControladorCanvasMemoria : MonoBehaviour
{
    [Header("Sprites de los siete colores")]
    public Sprite[] spritesColores;

    [Header("Indicadores del Canvas")]
    public Image[] indicadores;

    [Header("Textos")]
    public TextMeshProUGUI textoEstado;

    [Header("Boton")]
    public Button botonRepetir;

    [Header("Sonido de la secuencia")]
    public AudioSource sonidoColor;
    public AudioClip tonoColor;

    [Header("Velocidad de la secuencia")]
    public float duracionColor = 0.9f;
    public float pausaEntreColores = 0.3f;

    [Header("Mensajes del jugador")]
    public ModoMemoriaManager modoMemoriaManager;

    private int[] secuenciaActual;
    private Coroutine rutinaSecuencia;
    private bool reproduciendo = false;

    void Start()
    {
        OcultarIndicadores();

        if (botonRepetir != null)
            botonRepetir.interactable = false;

        if (textoEstado != null)
            textoEstado.text = "PREPARATE PARA MEMORIZAR";
    }

    void OcultarIndicadores()
    {
        if (indicadores == null)
            return;

        foreach (Image indicador in indicadores)
        {
            if (indicador != null)
                indicador.enabled = false;
        }
    }

    // Recibe la secuencia generada por el GameManager.
    public void MostrarSecuencia(int[] nuevaSecuencia)
    {
        if (nuevaSecuencia == null || nuevaSecuencia.Length == 0)
            return;

        if (rutinaSecuencia != null)
            StopCoroutine(rutinaSecuencia);

        secuenciaActual = (int[])nuevaSecuencia.Clone();

        rutinaSecuencia = StartCoroutine(
            ReproducirSecuencia()
        );
    }

    IEnumerator ReproducirSecuencia()
    {
        reproduciendo = true;

        if (botonRepetir != null)
            botonRepetir.interactable = false;

        if (modoMemoriaManager != null)
            modoMemoriaManager.MostrarMensajeSecuenciaTerminada();

        if (textoEstado != null)
            textoEstado.text = "OBSERVA Y RECUERDA EL ORDEN";

        OcultarIndicadores();

        yield return new WaitForSeconds(1f);

        for (int i = 0; i < secuenciaActual.Length; i++)
        {
            int indiceColor = secuenciaActual[i];

            if (i < indicadores.Length &&
                indiceColor >= 0 &&
                indiceColor < spritesColores.Length)
            {
                Image indicador = indicadores[i];

                if (indicador != null)
                {
                    // Mostrar el color correspondiente.
                    indicador.sprite = spritesColores[indiceColor];
                    indicador.enabled = true;

                    // Reproducir un tono corto al aparecer el color.
                    if (sonidoColor != null && tonoColor != null)
                    {
                        sonidoColor.PlayOneShot(tonoColor);
                    }
                }
            }

            yield return new WaitForSeconds(duracionColor);

            if (i < indicadores.Length &&
                indicadores[i] != null)
            {
                indicadores[i].enabled = false;
            }

            yield return new WaitForSeconds(pausaEntreColores);
        }

        reproduciendo = false;

        if (textoEstado != null)
            textoEstado.text = "SECUENCIA FINALIZADA";

        if (botonRepetir != null)
            botonRepetir.interactable = true;

        rutinaSecuencia = null;
    }

    // Se conecta al boton REPETIR SECUENCIA.
    public void RepetirSecuencia()
    {
        if (reproduciendo || secuenciaActual == null)
            return;

        MostrarSecuencia(secuenciaActual);
    }
}

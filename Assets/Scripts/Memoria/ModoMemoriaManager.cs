
using UnityEngine;
using TMPro;
using System.Collections;

public class ModoMemoriaManager : MonoBehaviour
{
    [Header("Configuracion de la partida")]
    public float tiempoInicial = 180f;

    [Header("Canvas")]
    public ControladorCanvasMemoria controladorCanvas;
    public TextMeshProUGUI textoTiempo;
    public TextMeshProUGUI textoProgreso;

    [Header("Mensajes para el jugador VR")]
    public MensajesJugadorVR mensajesJugador;

    [Header("Paneles finales")]
    public GameObject panelVictoria;
    public GameObject panelGameOver;

    [Header("Sonidos")]
    public AudioSource sonidoCheck;
    public AudioSource sonidoError;
    public AudioSource sonidoVictoria;
    public AudioSource sonidoDerrota;
    public AudioSource sonidoReloj;

    [Header("Control de modos")]
    public ControladorModos controladorModos;

    private int[] secuencia = new int[7];
    private int entregasCorrectas = 0;

    private float tiempoRestante;
    private bool juegoTerminado = false;

    void Start()
    {
        tiempoRestante = tiempoInicial;

        if (panelVictoria != null)
            panelVictoria.SetActive(false);

        if (panelGameOver != null)
            panelGameOver.SetActive(false);

        ActualizarProgreso();
        ActualizarTiempo();

        GenerarSecuencia();

        if (sonidoReloj != null)
            sonidoReloj.Play();

        StartCoroutine(IniciarSecuencia());
    }

    void Update()
    {
        if (juegoTerminado)
            return;

        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0f)
        {
            tiempoRestante = 0f;
            TerminarJuego(false);
        }

        ActualizarTiempo();
    }

    void GenerarSecuencia()
    {
        // Los siete colores: indices del 0 al 6.
        for (int i = 0; i < secuencia.Length; i++)
        {
            secuencia[i] = i;
        }

        // Mezclar aleatoriamente los colores.
        for (int i = secuencia.Length - 1; i > 0; i--)
        {
            int aleatorio = Random.Range(0, i + 1);

            int temporal = secuencia[i];
            secuencia[i] = secuencia[aleatorio];
            secuencia[aleatorio] = temporal;
        }

        Debug.Log("Secuencia generada:");

        for (int i = 0; i < secuencia.Length; i++)
        {
            Debug.Log("Posicion " + (i + 1) +
                      ": color " + secuencia[i]);
        }
    }

    IEnumerator IniciarSecuencia()
    {

        // Dar tiempo al jugador para leer la instrucción.
        yield return new WaitForSeconds(6f);

        if (controladorCanvas != null)
            controladorCanvas.MostrarSecuencia(secuencia);
    }

    void ActualizarTiempo()
    {
        int minutos = Mathf.FloorToInt(tiempoRestante / 60);
        int segundos = Mathf.FloorToInt(tiempoRestante % 60);

        string tiempo = minutos.ToString("00") + ":" +
                        segundos.ToString("00");

        if (textoTiempo != null)
            textoTiempo.text = tiempo;
    }

    void ActualizarProgreso()
    {
        if (textoProgreso != null)
        {
            textoProgreso.text = entregasCorrectas + " / 7";
        }
    }

    // Consulta el siguiente color que debe entregarse.
    public int ObtenerSiguienteColor()
    {
        if (juegoTerminado || entregasCorrectas >= 7)
            return -1;

        return secuencia[entregasCorrectas];
    }

    // Comprueba si la muestra corresponde al orden.
    public bool RegistrarEntrega(
        int indiceColor,
        GameObject panelErrorDelRecipiente)
    {
        if (juegoTerminado)
            return false;

        int colorEsperado = ObtenerSiguienteColor();

        if (indiceColor != colorEsperado)
        {
            // Activar solamente el panel del recipiente utilizado.
            if (panelErrorDelRecipiente != null)
            {
                panelErrorDelRecipiente.SetActive(true);
            }

            if (sonidoError != null)
                sonidoError.Play();

            if (mensajesJugador != null)
            {
                mensajesJugador.MostrarMensaje(
                    "Orden incorrecto. Esa no es la muestra que corresponde. Intenta nuevamente.",
                    3f
                );
            }

            Debug.Log("Muestra incorrecta. Intenta nuevamente.");

            return false;
        }

        // La muestra es correcta.
        entregasCorrectas++;

        if (sonidoCheck != null)
            sonidoCheck.Play();

        ActualizarProgreso();

        if (mensajesJugador != null)
        {
            mensajesJugador.MostrarMensaje(
                "Muestra aceptada. Continúa con la siguiente posición.",
                2f
            );
        }

        Debug.Log("Muestra correcta: " +
                  entregasCorrectas + " / 7");

        // Comprobar si se completaron las siete entregas.
        if (entregasCorrectas >= 7)
            TerminarJuego(true);

        return true;
    }

    void TerminarJuego(bool victoria)
    {
        if (juegoTerminado)
            return;

        juegoTerminado = true;

        if (sonidoReloj != null)
            sonidoReloj.Stop();

        if (victoria)
        {
            if (panelVictoria != null)
                panelVictoria.SetActive(true);

            if (sonidoVictoria != null)
                sonidoVictoria.Play();

            Debug.Log("¡MODO MEMORIA COMPLETADO!");
        }
        else
        {
            if (panelGameOver != null)
                panelGameOver.SetActive(true);

            if (sonidoDerrota != null)
                sonidoDerrota.Play();

            Debug.Log("TIEMPO AGOTADO. FIN DE LA PARTIDA.");
        }
    }
    public void ReintentarPartida()
    {
        if (controladorModos != null)
            controladorModos.ReiniciarModoActual();
    }

    public void RegresarAlMenu()
    {
        if (controladorModos != null)
            controladorModos.VolverAlMenu();
    }
    public void MostrarMensajeSecuenciaTerminada()
    {
        if (mensajesJugador != null)
        {
            mensajesJugador.MostrarMensaje(
                "Secuencia completada. Ahora entrega las muestras en el orden que recuerdas.",
                5f
            );
        }
    }
}

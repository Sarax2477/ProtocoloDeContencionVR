
using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Configuracion de la partida")]
    public float tiempoInicial = 120f;

    [Header("Textos del HUD")]
    public TextMeshProUGUI textoTiempo;
    public TextMeshProUGUI textoProgreso;

    [Header("Mensajes para el jugador VR")]
    public MensajesJugadorVR mensajesJugador;

    [Header("Barra de progreso")]
    public Image rellenoProgreso;

    [Header("Tiempo en paneles de aviso")]
    public TextMeshProUGUI textoTiempoReactor;
    public TextMeshProUGUI textoTiempoAnalisis;
    public TextMeshProUGUI textoTiempoTerminal;

    [Header("Paneles finales")]
    public GameObject panelVictoria;
    public GameObject panelGameOver;

    [Header("Sonidos")]
    public AudioSource sonidoCheck;
    public AudioSource sonidoVictoria;
    public AudioSource sonidoDerrota;
    public AudioSource sonidoReloj;

    [Header("Eventos secundarios")]
    public EventoReactor eventoReactor;
    public EventoInvestigacion eventoInvestigacion;
    public ControladorTerminalSeguridad eventoTerminal;

    [Header("Control de modos")]
    public ControladorModos controladorModos;

    [Header("Avisos en pantalla")]
    public GameObject panelAvisoReactor;
    public GameObject panelAvisoAnalisis;
    public GameObject panelAvisoTerminal;

    private float tiempoRestante;
    private int muestrasEntregadas = 0;

    private bool juegoTerminado = false;
    private bool victoriaPendiente = false;

    // Control de la mision secundaria de la terminal.
    private bool desafioTerminalIniciado = false;
    private bool terminalResuelta = false;


    void Start()
    {
        tiempoRestante = tiempoInicial;

        if (panelVictoria != null)
            panelVictoria.SetActive(false);

        if (panelGameOver != null)
            panelGameOver.SetActive(false);

        if (panelAvisoReactor != null)
            panelAvisoReactor.SetActive(false);

        if (panelAvisoAnalisis != null)
            panelAvisoAnalisis.SetActive(false);

        if (panelAvisoTerminal != null)
            panelAvisoTerminal.SetActive(false);

        ActualizarProgreso();
        ActualizarTiempo();

        if (sonidoReloj != null)
            sonidoReloj.Play();

        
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


    void ActualizarTiempo()
    {
        int minutos = Mathf.FloorToInt(tiempoRestante / 60f);
        int segundos = Mathf.FloorToInt(tiempoRestante % 60f);

        string tiempo = minutos.ToString("00") + ":" +
                       segundos.ToString("00");

        // HUD principal.
        if (textoTiempo != null)
            textoTiempo.text = tiempo;

        // Panel del reactor.
        if (textoTiempoReactor != null)
            textoTiempoReactor.text = tiempo;

        // Panel de investigacion.
        if (textoTiempoAnalisis != null)
            textoTiempoAnalisis.text = tiempo;

        // Panel de terminal.
        if (textoTiempoTerminal != null)
            textoTiempoTerminal.text = tiempo;
    }


    public void RegistrarEntrega(string nombreMuestra)
    {
        if (juegoTerminado)
            return;

        muestrasEntregadas++;

        if (sonidoCheck != null)
            sonidoCheck.Play();

        ActualizarProgreso();


        // INTERACCION 1: emergencia del reactor.
        if (nombreMuestra == "Muestra_Azul")
        {
            MostrarAviso(panelAvisoReactor);

            if (eventoReactor != null)
                eventoReactor.ActivarEmergencia();

            if (mensajesJugador != null)
            {
                mensajesJugador.MostrarMensaje(
                    "¡ALERTA! Presiona el botón de emergencia del reactor.",
                    5f
                );
            }
        }


        // INTERACCION 2 Y 3: investigacion y purificacion.
        if (nombreMuestra == "Muestra_Roja")
        {
            MostrarAviso(panelAvisoAnalisis);

            if (eventoInvestigacion != null)
                eventoInvestigacion.IniciarInvestigacion();

            if (mensajesJugador != null)
            {
                mensajesJugador.MostrarMensaje(
                    "Busca la muestra desconocida y llévala a la zona de escáner.",
                    5f
                );
            }
        }


        // INTERACCION 4: terminal de seguridad.
        if (nombreMuestra == "Muestra_Verde")
        {
            // Evitar iniciar el desafio mas de una vez.
            if (!desafioTerminalIniciado && !terminalResuelta)
            {
                desafioTerminalIniciado = true;

                MostrarAviso(panelAvisoTerminal);

                if (eventoTerminal != null)
                {
                    eventoTerminal.IniciarDesafio();
                }
                else
                {
                    Debug.LogError(
                        "GameManager: falta asignar el eventoTerminal."
                    );
                }
            }
            if (mensajesJugador != null)
            {
                mensajesJugador.MostrarMensaje(
                    "Busca la tablet con el código e introdúcelo en la terminal. * borra y # confirma.",
                    6f
                );
            }
        }


        // Comprobar si ya se entregaron las tres muestras.
        if (muestrasEntregadas >= 3)
        {
            victoriaPendiente = true;
            IntentarVictoria();
        }
    }


    void ActualizarProgreso()
    {
        // Actualizar el texto: 0 / 3, 1 / 3, 2 / 3 o 3 / 3.
        if (textoProgreso != null)
        {
            textoProgreso.text = muestrasEntregadas + " / 3";
        }

        // Actualizar visualmente la barra.
        if (rellenoProgreso != null)
        {
            rellenoProgreso.fillAmount = muestrasEntregadas / 3f;
        }
    }


    // Se llama cuando el reactor se apaga.
    public void ReactorResuelto()
    {
        OcultarAvisoReactor();

        IntentarVictoria();
    }


    // Se llama cuando se instala el filtro morado.
    public void InvestigacionResuelta()
    {
        OcultarAvisoAnalisis();

        IntentarVictoria();
    }


    // Se llama cuando se introduce correctamente
    // el codigo de seguridad.
    public void TerminalResuelta()
    {
        if (terminalResuelta)
            return;

        terminalResuelta = true;

        if (panelAvisoTerminal != null)
            panelAvisoTerminal.SetActive(false);

        Debug.Log("Desafio de terminal completado.");

        IntentarVictoria();
    }


    // Comprueba que todos los objetivos esten completados.
    void IntentarVictoria()
    {
        if (!victoriaPendiente || juegoTerminado)
            return;


        // Reactor pendiente.
        bool reactorActivo =
            eventoReactor != null &&
            eventoReactor.EmergenciaActiva;


        // Investigacion pendiente.
        bool investigacionActiva =
            eventoInvestigacion != null &&
            eventoInvestigacion.SecuenciaActiva;


        // Terminal pendiente.
        bool terminalPendiente =
            desafioTerminalIniciado &&
            !terminalResuelta;


        // La victoria solo se permite cuando
        // las tres misiones secundarias estan resueltas.
        if (!reactorActivo &&
            !investigacionActiva &&
            !terminalPendiente)
        {
            victoriaPendiente = false;

            TerminarJuego(true);
        }
    }


    // Se llama si no se resuelve la emergencia del reactor.
    public void TerminarPorEmergencia()
    {
        if (!juegoTerminado)
            TerminarJuego(false);
    }


    void TerminarJuego(bool victoria)
    {
        if (juegoTerminado)
            return;

        juegoTerminado = true;


        // Detener iluminacion del reactor.
        if (eventoReactor != null)
            eventoReactor.DetenerLuzEmergencia();


        // Detener el reloj de la partida.
        if (sonidoReloj != null)
            sonidoReloj.Stop();


        if (victoria)
        {
            if (panelVictoria != null)
                panelVictoria.SetActive(true);

            if (sonidoVictoria != null)
                sonidoVictoria.Play();

            Debug.Log("¡MODO MISION COMPLETADO!");
        }
        else
        {
            if (panelGameOver != null)
                panelGameOver.SetActive(true);

            if (sonidoDerrota != null)
                sonidoDerrota.Play();


            // Apagar iluminacion de investigacion
            // si se pierde la partida.
            if (eventoInvestigacion != null)
                eventoInvestigacion.ApagarIluminacionPorGameOver();
        }
    }


    void MostrarAviso(GameObject panel)
    {
        if (panel == null)
            return;

        panel.SetActive(true);

        CanvasGroup grupo = panel.GetComponent<CanvasGroup>();

        if (grupo != null)
            grupo.alpha = 0f;

        StartCoroutine(AnimarAparicion(panel, grupo));
    }


    IEnumerator AnimarAparicion(GameObject panel, CanvasGroup grupo)
    {
        Transform escala = panel.transform;

        Vector3 escalaFinal = escala.localScale;
        Vector3 escalaInicial = escalaFinal * 0.90f;

        escala.localScale = escalaInicial;

        float tiempo = 0f;

        while (tiempo < 0.25f)
        {
            tiempo += Time.deltaTime;

            float avance = tiempo / 0.25f;

            escala.localScale = Vector3.Lerp(
                escalaInicial,
                escalaFinal,
                avance
            );

            if (grupo != null)
                grupo.alpha = avance;

            yield return null;
        }

        escala.localScale = escalaFinal;

        if (grupo != null)
            grupo.alpha = 1f;
    }


    public void OcultarAvisoReactor()
    {
        if (panelAvisoReactor != null)
            panelAvisoReactor.SetActive(false);
    }


    public void OcultarAvisoAnalisis()
    {
        if (panelAvisoAnalisis != null)
            panelAvisoAnalisis.SetActive(false);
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
}

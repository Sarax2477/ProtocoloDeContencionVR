
using UnityEngine;
using TMPro;

public class ControladorTerminalSeguridad : MonoBehaviour
{
    [Header("Pantalla de la terminal")]
    public TextMeshProUGUI textoCodigo;
    public TextMeshProUGUI textoEstado;

    [Header("Codigo de seguridad")]
    public string codigoCorrecto = "49259316";
    public int longitudCodigo = 8;

    [Header("Iluminacion de alerta")]
    public LuzIntermitente luzTerminal;

    [Header("Modo Mision")]
    public GameManager gameManager;

    [Header("Sonido de completado")]
    public AudioSource sonidoCheck;

    [Header("Alarma de terminal")]
    public AudioSource sonidoAlertaTerminal;

    [Header("Objetos que aparecen al iniciar el desafio")]
    public GameObject tablet;
    public GameObject canvasTerminal;
    public GameObject canvasBotones;

    private string codigoIngresado = "";
    private bool terminalDesbloqueada = false;
    private bool desafioIniciado = false;

    void Start()
    {
        codigoIngresado = "";
        terminalDesbloqueada = false;
        desafioIniciado = false;

        ActualizarPantalla();

        MostrarEstado("ESPERANDO ACTIVACION", "#FFD447");

        if (luzTerminal != null)
            luzTerminal.Apagar();

        if (tablet != null)
            tablet.SetActive(false);

        if (canvasTerminal != null)
            canvasTerminal.SetActive(false);

        if (canvasBotones != null)
            canvasBotones.SetActive(false);
    }

    // Se llama cuando el jugador entrega la muestra verde.
    public void IniciarDesafio()
    {
        if (desafioIniciado || terminalDesbloqueada)
            return;

        desafioIniciado = true;

        if (tablet != null)
            tablet.SetActive(true);

        if (canvasTerminal != null)
            canvasTerminal.SetActive(true);

        if (canvasBotones != null)
            canvasBotones.SetActive(true);

        codigoIngresado = "";
        ActualizarPantalla();

        MostrarEstado("TERMINAL BLOQUEADA", "#FF3030");

        if (luzTerminal != null)
            luzTerminal.Activar();

        if (sonidoAlertaTerminal != null)
            sonidoAlertaTerminal.Play();

        Debug.Log("Desafio de seguridad iniciado.");
    }

    public void PresionarTecla(string tecla)
    {
        if (!desafioIniciado || terminalDesbloqueada)
            return;

        // Asterisco: borrar el codigo.
        if (tecla == "*")
        {
            codigoIngresado = "";
            ActualizarPantalla();

            MostrarEstado("INGRESE EL CODIGO", "#FFD447");
            return;
        }

        // Numeral: comprobar el codigo.
        if (tecla == "#")
        {
            ComprobarCodigo();
            return;
        }

        // Solo aceptar numeros.
        if (tecla.Length != 1 ||
            tecla[0] < '0' ||
            tecla[0] > '9')
        {
            return;
        }

        // No permitir mas de seis digitos.
        if (codigoIngresado.Length >= longitudCodigo)
            return;

        codigoIngresado += tecla;

        ActualizarPantalla();

        MostrarEstado("INGRESE EL CODIGO", "#FFD447");
    }

    void ComprobarCodigo()
    {
        
        if (codigoIngresado.Length != longitudCodigo)
        {
            MostrarEstado("CODIGO INCOMPLETO", "#FF3030");
            return;
        }

        if (codigoIngresado == codigoCorrecto)
        {
            terminalDesbloqueada = true;

            if (sonidoAlertaTerminal != null)
                sonidoAlertaTerminal.Stop();

            MostrarEstado("ACCESO AUTORIZADO", "#43FF8B");

            if (luzTerminal != null)
                luzTerminal.Apagar();

            if (sonidoCheck != null)
                sonidoCheck.Play();

            Debug.Log("Terminal desbloqueada correctamente.");

            if (gameManager != null)
                gameManager.TerminalResuelta();
        }
        else
        {
            MostrarEstado("CODIGO INCORRECTO", "#FF3030");

            codigoIngresado = "";
            ActualizarPantalla();

            Debug.Log("Codigo incorrecto.");
        }
    }

    void ActualizarPantalla()
    {
        if (textoCodigo != null)
            textoCodigo.text = codigoIngresado;
    }

    void MostrarEstado(string mensaje, string colorHex)
    {
        if (textoEstado == null)
            return;

        textoEstado.text = mensaje;

        Color color;

        if (ColorUtility.TryParseHtmlString(colorHex, out color))
            textoEstado.color = color;
    }
    public bool TerminalCompletada
    {
        get { return terminalDesbloqueada; }
    }
}

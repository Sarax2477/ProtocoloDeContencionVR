using UnityEngine;
using TMPro;

public class EventoReactor : MonoBehaviour
{
    [Header("Paneles")]
    public GameObject panelNormal;
    public GameObject panelEmergencia;

    [Header("Cuenta regresiva")]
    public TextMeshProUGUI textoCuentaRegresiva;
    public float tiempoEmergencia = 10f;

    [Header("Sonido")]
    public AudioSource alarmaReactor;

    [Header("Game Manager")]
    public GameManager gameManager;

    [Header("Iluminacion de emergencia")]
    public LuzIntermitente luzReactor;

    private float tiempoRestante;
    private bool emergenciaActiva = false;

    public bool EmergenciaActiva
    {
        get { return emergenciaActiva; }
    }

    void Start()
    {
        if (panelNormal != null)
            panelNormal.SetActive(true);

        if (panelEmergencia != null)
            panelEmergencia.SetActive(false);

        if (alarmaReactor != null)
            alarmaReactor.Stop();
    }

    void Update()
    {
        if (!emergenciaActiva)
            return;

        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0)
        {
            tiempoRestante = 0;
            ActualizarContador();

            emergenciaActiva = false;

            if (alarmaReactor != null)
                alarmaReactor.Stop();

            if (luzReactor != null)
                luzReactor.Apagar();

            gameManager.TerminarPorEmergencia();
            return;
        }

        ActualizarContador();
    }

    public void ActivarEmergencia()
    {
        if (emergenciaActiva)
            return;

        emergenciaActiva = true;
        tiempoRestante = tiempoEmergencia;

        if (panelNormal != null)
            panelNormal.SetActive(false);

        if (panelEmergencia != null)
            panelEmergencia.SetActive(true);

        if (alarmaReactor != null)
            alarmaReactor.Play();

        if (luzReactor != null)
            luzReactor.Activar();

        ActualizarContador();

        Debug.Log("¡ALERTA! Sobrecarga del reactor.");
    }

    void ActualizarContador()
    {
        if (textoCuentaRegresiva == null)
            return;

        int segundos = Mathf.CeilToInt(tiempoRestante);
        textoCuentaRegresiva.text = "00:" + segundos.ToString("00");
    }

    public void ApagarReactor()
    {
        if (!emergenciaActiva)
            return;

        emergenciaActiva = false;

        if (alarmaReactor != null)
            alarmaReactor.Stop();

        if (panelEmergencia != null)
            panelEmergencia.SetActive(false);

        if (panelNormal != null)
            panelNormal.SetActive(true);

        if (luzReactor != null)
            luzReactor.Apagar();

        Debug.Log("Reactor estabilizado.");

        gameManager.ReactorResuelto();
    }
    public void DetenerLuzEmergencia()
    {
        if (luzReactor != null)
            luzReactor.Apagar();
    }
}

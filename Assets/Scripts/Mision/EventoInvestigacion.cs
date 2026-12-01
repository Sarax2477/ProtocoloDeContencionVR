
using UnityEngine;
using UnityEngine.Video;
using System.Collections;

public class EventoInvestigacion : MonoBehaviour
{
    [Header("Paneles")]
    public GameObject panelAviso;
    public GameObject panelVideo;
    public GameObject panelResultado;
    public GameObject panelCompletado;

    [Header("Video")]
    public VideoPlayer reproductor;
    public float duracionVideo = 4f;

    [Header("Sonidos")]
    public AudioSource sonidoAlertaInvestigacion;
    public AudioSource sonidoMuestra;
    public AudioSource sonidoAnalisis;
    public AudioSource sonidoAnomalia;
    public AudioSource sonidoVozPurificacion;

    [Header("Objetos")]
    public GameObject filtroRepuesto;

    [Header("Game Manager")]
    public GameManager gameManager;

    [Header("Iluminacion del escaner")]
    public LuzIntermitente luzEscaner;

    [Header("Iluminacion de purificacion")]
    public Light luzPurificacion;
    private bool secuenciaActiva = false;
    private bool analisisIniciado = false;
    private bool analisisCompletado = false;
    private bool filtroInstalado = false;

    public bool SecuenciaActiva
    {
        get { return secuenciaActiva; }
    }

    void Start()
    {
        if (panelAviso != null)
            panelAviso.SetActive(false);

        if (panelVideo != null)
            panelVideo.SetActive(false);

        if (panelResultado != null)
            panelResultado.SetActive(false);

        if (panelCompletado != null)
            panelCompletado.SetActive(false);

        if (filtroRepuesto != null)
            filtroRepuesto.SetActive(false);

        if (reproductor != null)
            reproductor.Stop();

        // Al iniciar, el escaner no debe parpadear.
        if (luzEscaner != null)
            luzEscaner.Apagar();

        // La luz de purificacion comienza apagada.
        if (luzPurificacion != null)
            luzPurificacion.enabled = false;
    }

    public void IniciarInvestigacion()
    {
        if (secuenciaActiva)
            return;

        secuenciaActiva = true;

        if (panelAviso != null)
            panelAviso.SetActive(true);
        if (sonidoAlertaInvestigacion != null)
            sonidoAlertaInvestigacion.Play();
        if (luzEscaner != null)
            luzEscaner.Activar();

        Debug.Log("Investigación iniciada.");
    }

    public void AnalizarMuestra(GameObject objeto)
    {
        if (!secuenciaActiva || analisisIniciado)
            return;

        if (objeto.name != "Muestra_Desconocida")
            return;

        analisisIniciado = true;
        if (sonidoMuestra != null)
            sonidoMuestra.Play();

        Rigidbody rb = objeto.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        objeto.SetActive(false);

        StartCoroutine(ReproducirAnalisis());
    }

    IEnumerator ReproducirAnalisis()
    {
        if (panelAviso != null)
            panelAviso.SetActive(false);

        if (panelVideo != null)
            panelVideo.SetActive(true);
        if (sonidoAnalisis != null)
            sonidoAnalisis.Play();

        if (reproductor != null)
        {
            reproductor.Stop();
            reproductor.Play();
        }

        yield return new WaitForSeconds(duracionVideo);

        if (reproductor != null)
            reproductor.Stop();

        if (panelVideo != null)
            panelVideo.SetActive(false);
        if (sonidoAnalisis != null)
            sonidoAnalisis.Stop();

        if (panelResultado != null)
            panelResultado.SetActive(true);

        if (sonidoAnomalia != null)
            sonidoAnomalia.Play();

        // El analisis termino: apagar la luz amarilla.
        if (luzEscaner != null)
            luzEscaner.Apagar();

        analisisCompletado = true;

        if (filtroRepuesto != null)
            filtroRepuesto.SetActive(true);

        // El filtro ya esta disponible: activar luz violeta.
        if (luzPurificacion != null)
        {
            luzPurificacion.color = new Color(0.65f, 0.15f, 1f);
            luzPurificacion.intensity = 1.2f;
            luzPurificacion.enabled = true;
        }

        Debug.Log("Análisis completado. Filtro disponible.");
    }

    public void InstalarFiltro(
        GameObject objeto,
        Transform puntoInstalacion)
    {
        if (!secuenciaActiva || !analisisCompletado ||
            filtroInstalado)
            return;

        if (objeto.name != "Filtro_Repuesto")
            return;

        filtroInstalado = true;
        secuenciaActiva = false;

        Rigidbody rb = objeto.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        Collider[] colliders = objeto.GetComponentsInChildren<Collider>();

        foreach (Collider col in colliders)
            col.enabled = false;

        objeto.transform.SetParent(puntoInstalacion);
        objeto.transform.localPosition = Vector3.zero;
        objeto.transform.localRotation = Quaternion.identity;

        if (panelResultado != null)
            panelResultado.SetActive(false);

        // El filtro fue instalado: purificacion estabilizada.
        if (luzPurificacion != null)
        {
            luzPurificacion.color = Color.cyan;
            luzPurificacion.intensity = 2f;
            luzPurificacion.enabled = true;
        }

        if (panelCompletado != null)
            panelCompletado.SetActive(true);
        if (sonidoVozPurificacion != null)
            sonidoVozPurificacion.Play();

        Debug.Log("PROTOCOLO COMPLETADO: filtro instalado.");

        if (gameManager != null)
            gameManager.InvestigacionResuelta();
    }
    public void ApagarIluminacionPorGameOver()
    {
        if (luzEscaner != null)
            luzEscaner.Apagar();

        if (luzPurificacion != null)
            luzPurificacion.enabled = false;
    }
}

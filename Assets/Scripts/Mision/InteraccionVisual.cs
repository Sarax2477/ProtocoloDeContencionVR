
using UnityEngine;

public class InteraccionVisual : MonoBehaviour
{
    public GameObject objetoActivar;
    public AudioSource audioActivacion;

    private bool activado = false;

    void Start()
    {
        if (objetoActivar != null)
        {
            objetoActivar.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (activado || !EsJugador(other))
            return;

        activado = true;

        // Mostrar el mensaje del reactor
        if (objetoActivar != null)
        {
            objetoActivar.SetActive(true);
        }

        // Reproducir el sonido de activación
        if (audioActivacion != null &&
            audioActivacion.clip != null)
        {
            audioActivacion.Play();
        }

        Debug.Log("Interacción activada: " + gameObject.name);
    }

    bool EsJugador(Collider other)
    {
        return other.CompareTag("Player") ||
               other.transform.root.CompareTag("Player");
    }
}

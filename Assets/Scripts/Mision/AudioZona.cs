
using UnityEngine;

public class AudioZona : MonoBehaviour
{
    public AudioSource fuenteAudio;

    private void OnTriggerEnter(Collider other)
    {
        if (!EsJugador(other))
            return;

        if (fuenteAudio != null &&
            fuenteAudio.clip != null &&
            !fuenteAudio.isPlaying)
        {
            fuenteAudio.Play();
            Debug.Log("Audio reproducido: " + gameObject.name);
        }
    }

    private bool EsJugador(Collider other)
    {
        return other.CompareTag("Player") ||
               other.transform.root.CompareTag("Player");
    }
}

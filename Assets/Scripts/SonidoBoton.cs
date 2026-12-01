
using UnityEngine;

public class SonidoBoton : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip sonidoClick;

    public void ReproducirClick()
    {
        if (audioSource != null && sonidoClick != null)
        {
            audioSource.PlayOneShot(sonidoClick);
        }
    }
}

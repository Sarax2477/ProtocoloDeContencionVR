
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
[RequireComponent(typeof(AudioSource))]
public class SonidoAlAgarrar : MonoBehaviour
{
    private XRGrabInteractable objetoAgarrable;
    private AudioSource sonido;

    void Awake()
    {
        objetoAgarrable = GetComponent<XRGrabInteractable>();
        sonido = GetComponent<AudioSource>();
    }

    void OnEnable()
    {
        objetoAgarrable.selectEntered.AddListener(
            ReproducirSonido
        );
    }

    void OnDisable()
    {
        objetoAgarrable.selectEntered.RemoveListener(
            ReproducirSonido
        );
    }

    void ReproducirSonido(SelectEnterEventArgs argumentos)
    {
        if (sonido != null && sonido.clip != null)
        {
            sonido.PlayOneShot(sonido.clip);
        }
    }
}


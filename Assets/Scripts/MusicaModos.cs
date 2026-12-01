
using UnityEngine;

public class MusicaModos : MonoBehaviour
{
    [Header("Audio Source")]
    public AudioSource musicaSource;

    [Header("Musicas de cada modo")]
    public AudioClip musicaMenu;
    public AudioClip musicaMision;
    public AudioClip musicaMemoria;
    public AudioClip musicaSupervivencia;

    [Header("Volumen")]
    [Range(0f, 1f)]
    public float volumenMusica = 0.18f;

    void Awake()
    {
        if (musicaSource != null)
        {
            musicaSource.playOnAwake = false;
            musicaSource.loop = true;
            musicaSource.spatialBlend = 0f;
            musicaSource.volume = volumenMusica;
        }
    }

    public void ReproducirMenu()
    {
        Reproducir(musicaMenu);
    }

    public void ReproducirModo(int modo)
    {
        switch (modo)
        {
            case 0:
                Reproducir(musicaMision);
                break;

            case 1:
                Reproducir(musicaMemoria);
                break;

            case 2:
                Reproducir(musicaSupervivencia);
                break;
        }
    }

    void Reproducir(AudioClip cancion)
    {
        if (musicaSource == null || cancion == null)
            return;

        // Evitar que dos canciones se superpongan.
        musicaSource.Stop();

        musicaSource.clip = cancion;
        musicaSource.volume = volumenMusica;
        musicaSource.loop = true;

        musicaSource.Play();
    }
}

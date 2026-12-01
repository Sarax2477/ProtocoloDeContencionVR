
using UnityEngine;
using UnityEngine.SceneManagement;

public class ControladorModos : MonoBehaviour
{
    [Header("Menu principal")]
    public GameObject canvasMenu;

    [Header("Contenedores de modos")]
    public GameObject modoMision;
    public GameObject modoMemoria;
    public GameObject modoSupervivencia;

    [Header("Musica")]
    public MusicaModos musicaModos;

    // -1 = Menu, 0 = Mision, 1 = Memoria, 2 = Supervivencia.
    private static int modoAlIniciar = -1;

    private int modoActual = -1;

    void Start()
    {
        if (modoAlIniciar != -1)
        {
            int modoSeleccionado = modoAlIniciar;
            modoAlIniciar = -1;

            IniciarModo(modoSeleccionado);
        }
        else
        {
            if (canvasMenu != null)
                canvasMenu.SetActive(true);

            // Musica del menu principal.
            if (musicaModos != null)
                musicaModos.ReproducirMenu();

            DesactivarTodosLosModos();
        }
    }

    void DesactivarTodosLosModos()
    {
        if (modoMision != null)
            modoMision.SetActive(false);

        if (modoMemoria != null)
            modoMemoria.SetActive(false);

        if (modoSupervivencia != null)
            modoSupervivencia.SetActive(false);
    }

    void IniciarModo(int numeroModo)
    {
        DesactivarTodosLosModos();

        if (canvasMenu != null)
            canvasMenu.SetActive(false);

        modoActual = numeroModo;

        switch (numeroModo)
        {
            case 0:
                if (modoMision != null)
                    modoMision.SetActive(true);

                Debug.Log("MODO MISION INICIADO");
                break;

            case 1:
                if (modoMemoria != null)
                    modoMemoria.SetActive(true);

                Debug.Log("MODO MEMORIA INICIADO");
                break;

            case 2:
                if (modoSupervivencia != null)
                    modoSupervivencia.SetActive(true);

                Debug.Log("MODO SUPERVIVENCIA INICIADO");
                break;
        }
        // Cambiar musica segun el modo seleccionado.
        if (musicaModos != null)
            musicaModos.ReproducirModo(numeroModo);
    }

    public void SeleccionarMision()
    {
        IniciarModo(0);
    }

    public void SeleccionarMemoria()
    {
        IniciarModo(1);
    }

    public void SeleccionarSupervivencia()
    {
        IniciarModo(2);
    }

    // Reinicia el modo que se está jugando.
    public void ReiniciarModoActual()
    {
        if (modoActual == -1)
            return;

        modoAlIniciar = modoActual;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    // Recarga la escena y muestra el menu principal.
    public void VolverAlMenu()
    {
        modoAlIniciar = -1;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}

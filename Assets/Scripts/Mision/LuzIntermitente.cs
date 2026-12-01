
using UnityEngine;
using System.Collections;

public class LuzIntermitente : MonoBehaviour
{
    [Header("Luces que parpadearan")]
    public Light[] luces;

    [Header("Configuracion")]
    public float intervalo = 0.5f;

    private Coroutine rutina;

    void Start()
    {
        Apagar();
    }

    public void Activar()
    {
        if (rutina != null)
            StopCoroutine(rutina);

        rutina = StartCoroutine(Parpadear());
    }

    public void Apagar()
    {
        if (rutina != null)
        {
            StopCoroutine(rutina);
            rutina = null;
        }

        foreach (Light luz in luces)
        {
            if (luz != null)
                luz.enabled = false;
        }
    }

    IEnumerator Parpadear()
    {
        while (true)
        {
            foreach (Light luz in luces)
            {
                if (luz != null)
                    luz.enabled = !luz.enabled;
            }

            yield return new WaitForSeconds(intervalo);
        }
    }
}

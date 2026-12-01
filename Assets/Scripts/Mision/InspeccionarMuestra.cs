
using UnityEngine;

public class InspeccionarMuestra : MonoBehaviour
{
    public Renderer indicador;
    public Color colorNormal = Color.blue;
    public Color colorAlerta = Color.red;

    private bool inspeccionada = false;

    void Start()
    {
        if (indicador != null)
        {
            indicador.material.color = colorNormal;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (inspeccionada)
            return;

        // Reconocer al jugador por su Character Controller
        CharacterController controlador =
            other.GetComponent<CharacterController>();

        if (controlador == null)
            controlador =
                other.GetComponentInParent<CharacterController>();

        if (controlador == null)
            return;

        inspeccionada = true;

        if (indicador != null)
        {
            indicador.material.color = colorAlerta;
        }

        Debug.Log("Muestra inspeccionada: anomalía detectada");
    }
}


using UnityEngine;

public class ZonaEntregaMemoria : MonoBehaviour
{
    [Header("Color que acepta este recipiente")]
    public int indiceColorRecipiente;

    [Header("Panel de error de este recipiente")]
    public GameObject panelErrorRecipiente;

    [Header("Controlador del modo memoria")]
    public ModoMemoriaManager manager;

    private void OnTriggerEnter(Collider other)
    {
        GameObject objetoMuestra;

        if (other.attachedRigidbody != null)
        {
            objetoMuestra = other.attachedRigidbody.gameObject;
        }
        else
        {
            objetoMuestra = other.transform.root.gameObject;
        }

        IdentificadorMuestraMemoria identificador =
            objetoMuestra.GetComponent<IdentificadorMuestraMemoria>();

        if (identificador == null)
        {
            identificador =
                other.GetComponentInParent<IdentificadorMuestraMemoria>();
        }

        if (identificador == null || manager == null)
            return;

        bool correcta = manager.RegistrarEntrega(
            identificador.indiceColor,
            panelErrorRecipiente
        );

        if (correcta)
        {
            objetoMuestra.SetActive(false);

            Debug.Log("Muestra entregada correctamente.");
        }
        else
        {
            Debug.Log("Orden incorrecto en: " + gameObject.name);
        }
    }
}

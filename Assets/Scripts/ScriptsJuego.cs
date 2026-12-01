
using UnityEngine;

public class ZonaEntrega : MonoBehaviour
{
    public string nombreMuestraEsperada;
    public GameManager gameManager;

    private bool recibida = false;

    private void OnTriggerEnter(Collider other)
    {
        if (recibida)
            return;

        GameObject objeto;

        if (other.attachedRigidbody != null)
        {
            objeto = other.attachedRigidbody.gameObject;
        }
        else
        {
            objeto = other.transform.root.gameObject;
        }

        if (objeto.name != nombreMuestraEsperada)
            return;

        recibida = true;

        Rigidbody rb = objeto.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        objeto.transform.SetParent(transform);
        objeto.transform.localPosition = Vector3.zero;

        if (gameManager != null)
        {
            gameManager.RegistrarEntrega(nombreMuestraEsperada);
        }

        Debug.Log("Muestra entregada correctamente: " +
            nombreMuestraEsperada);
    }
}

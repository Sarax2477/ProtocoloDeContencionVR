
using UnityEngine;

public class ZonaAnalisis : MonoBehaviour
{
    public EventoInvestigacion eventoInvestigacion;

    private void OnTriggerEnter(Collider other)
    {
        GameObject objeto;

        if (other.attachedRigidbody != null)
            objeto = other.attachedRigidbody.gameObject;
        else
            objeto = other.transform.root.gameObject;

        eventoInvestigacion.AnalizarMuestra(objeto);
    }
}

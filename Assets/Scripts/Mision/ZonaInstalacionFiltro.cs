
using UnityEngine;

public class ZonaInstalacionFiltro : MonoBehaviour
{
    public EventoInvestigacion eventoInvestigacion;

    private void OnTriggerEnter(Collider other)
    {
        GameObject objeto;

        if (other.attachedRigidbody != null)
            objeto = other.attachedRigidbody.gameObject;
        else
            objeto = other.transform.root.gameObject;

        eventoInvestigacion.InstalarFiltro(objeto, transform);
    }
}

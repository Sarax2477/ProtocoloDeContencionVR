
using UnityEngine;
using UnityEngine.UI;

public class TeclaTerminalUI : MonoBehaviour
{
    [Header("Valor de la tecla")]
    public string valorTecla;

    [Header("Terminal")]
    public ControladorTerminalSeguridad terminal;

    [Header("Boton")]
    public Button boton;

    void Start()
    {
        if (boton == null)
            boton = GetComponent<Button>();

        if (boton != null)
            boton.onClick.AddListener(Presionar);
    }

    void OnDestroy()
    {
        if (boton != null)
            boton.onClick.RemoveListener(Presionar);
    }

    void Presionar()
    {
        if (terminal != null)
            terminal.PresionarTecla(valorTecla);
    }
}

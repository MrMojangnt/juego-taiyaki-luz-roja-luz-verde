using UnityEngine;

public class Estadito : MonoBehaviour
{
    public static Estados estadoActual;
    public EscenarioController escenarioScript;

    public void Start()
    {
        estadoActual = escenarioScript.estadoActual;
    }

    public void Update()
    {
        estadoActual = escenarioScript.estadoActual;
    }
}
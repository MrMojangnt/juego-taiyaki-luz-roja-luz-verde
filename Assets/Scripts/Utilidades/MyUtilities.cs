using System;
using UnityEngine;

public class MyUtilities : MonoBehaviour
{
    public static void DesactivarCanvas(GameObject objeto)
    {
        var escenariosCanvas = objeto.GetComponentsInChildren<Canvas>();

        foreach (Canvas i in escenariosCanvas)
        {
            i.enabled = false;
        }
    }

    public static Canvas BuscarCanvasPorSiAcasoSonNulos(string tag, GameObject objeto)
    {
        var escenariosCanvas = objeto.GetComponentsInChildren<Canvas>();

        foreach (Canvas i in escenariosCanvas)
        {
            if (i.CompareTag(tag) == true)
            {
                return i;
            }
        }

        return null;
    }
}
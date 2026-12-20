using UnityEngine;

public class Player : MonoBehaviour
{
    [Range(0,3)]
    public int vidaActual;
    public const int vidaMaxima = 3;

    public bool ModoInvertido = false; //es para despues para que por cierto item se le inviertan los controles
    
    public float velocidad;

    private void Start()
    {
        velocidad = 5f;
    }
}
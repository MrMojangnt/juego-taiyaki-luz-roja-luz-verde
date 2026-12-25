using UnityEngine;

public class Player : MonoBehaviour
{
    [Range(0, 3)]
    public int vidaActual;
    public const int vidaMaxima = 3;

    public Vector2 posRespawn = new Vector2(-7.74f, -3.09f);

    [SerializeField] public Transform jugadorVisual;
    [SerializeField] public Animaciones animacionesScript;
    public static bool isAlive;//alch las variables en ingles suenan mejor

    public bool ModoInvertido = false; //es para despues para que por cierto item se le inviertan los controles

    public float velocidad;

    private void Start()
    {
        isAlive = true;
        vidaActual = 3;
        velocidad = 1f;
    }

    private void Update()
    {
        if (vidaActual == 0)
        {
            Morir();
        }
    }

    public void Morir()
    {
        velocidad = 0f;
        isAlive = false;
        gameObject.SetActive(false);
    }
}
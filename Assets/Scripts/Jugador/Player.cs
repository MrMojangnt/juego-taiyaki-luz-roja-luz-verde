using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Range(0, 3)]
    public int vidaActual;
    public const int vidaMaxima = 3;

    public Vector2 posRespawn = new Vector2(-7.74f, -3.09f);

    [Header("Scripts")]
    [SerializeField] public Transform jugadorVisual;
    [SerializeField] public Animaciones animacionesScript;
    [SerializeField] public AudioSFX audioJuegoScript;
    [SerializeField] public SemaforoController semaforoControllerScript;

    [SerializeField] public Collider2D collidersito;
    public static bool isAlive;//alch las variables en ingles suenan mejor
    public static bool isMoving;

    public bool ModoInvertido = false; //es para despues para que por cierto item se le inviertan los controles

    public float velocidad;

    private void Start()
    {
        if (InicializarVariables() == false) return;

        isAlive = true;
        vidaActual = 3;
        velocidad = 2f;
    }

    private void Update()
    {
        if (EscenarioJuego.hiteado == true)
        {
            collidersito.enabled = false;
            velocidad = 0f;
        }
        else
        {
            collidersito.enabled = true;
        }

        if (EscenarioJuego.puedeRespawnear == true)
        {
            transform.position = posRespawn;
            velocidad = 2f;
            EscenarioJuego.puedeRespawnear = false;
        }
    }

    private void FixedUpdate()
    {
        if (Player.isAlive == false || EscenarioJuego.hiteado == true)
        {
            return;
        }

        if (SemaforoController.luz == ColorLuz.Rojo && Player.isMoving == true)
        {
            Player.isMoving = false;
            semaforoControllerScript.enabled = false;
            semaforoControllerScript.jugando = true;
            semaforoControllerScript.enabled = true;
            Player.VerificarMuerteORespawn(this);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Vehiculo"))
        {
            audioJuegoScript.ReproducirHitSound();
        }
    }

    public void Morir()
    {
        velocidad = 0f;
        isAlive = false;
        EscenarioJuego.hiteado = false;
        EscenarioJuego.puedeRespawnear = false;
        gameObject.SetActive(false);
    }

    public static void VerificarMuerteORespawn(Player jugador)
    {
        if (EscenarioJuego.hiteado == true) return;

        EscenarioJuego.hiteado = true;
        if (jugador.vidaActual > 1)
        {
            jugador.vidaActual--;
            jugador.velocidad = 0f;
            jugador.animacionesScript.ActivarGolpe();
            jugador.audioJuegoScript.ReproducirHitSound();
        }
        else
        {
            jugador.vidaActual--;
            Player.isAlive = false;
            jugador.Morir();
        }
    }

    private bool InicializarVariables()
    {
        if (jugadorVisual == null)
        {
            jugadorVisual = transform.GetChild(0);
        }

        if (jugadorVisual == null)
        {
            Debug.LogError("No hay un objeto hijo asignado al objeto del jugador");
            return false;
        }

        if (animacionesScript == null)
        {
            animacionesScript = jugadorVisual.GetComponent<Animaciones>();
        }

        if (animacionesScript == null)
        {
            Debug.LogError("No hay script de animaciones en el objeto hijo del jugador");
            return false;
        }

        if (collidersito == null)
        {
            collidersito = GetComponent<Collider2D>();
        }

        if (collidersito == null)
        {
            Debug.LogError("No hay collider para el objeto del player");
            return false;
        }

        return true;
    }
}
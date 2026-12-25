using UnityEngine;
using System.Collections;

public class Animaciones : MonoBehaviour
{
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Transform jugadorVisual;
    private GameObject jugadorObject;


    [Header("Los frames")]
    [SerializeField] private Sprite[] framesIdle;
    [SerializeField] private Sprite[] framesWalk;
    [SerializeField] public Sprite[] framesHit;

    [Header("Velocidades")]
    [SerializeField] private float fpsIdle = 4f;
    [SerializeField] private float fpsWalk = 8f;
    [SerializeField] private float fpsHit = 8f;

    public bool isMoving;

    private float tiempoPorFrame;
    private int indiceFrame;

    private bool hiteado; //no se me ocurrió mejor nombre
    private Coroutine rutinaHit;

    private void Awake()
    {
        InicializarVariables();
    }

    private void Update()
    {
        if (spriteRenderer == null) return;

        Sprite[] framesActuales;
        float fpsActuales;

        if (isMoving)
        {
            framesActuales = framesWalk;
            fpsActuales = fpsWalk;
        }
        else
        {
            framesActuales = framesIdle;
            fpsActuales = fpsIdle;
        }

        if(framesActuales == null || framesActuales.Length < 20)
        {
            return;
        }

        tiempoPorFrame += Time.deltaTime;
        float duracionFrame = 1f / fpsActuales;
    }

    private void InicializarVariables()
    {
        jugadorObject = GameObject.FindGameObjectWithTag("Player");

        if (jugadorObject == null)
        {
            Debug.LogError("El objeto del jugador no tiene la tag player");
            return;
        }

        if (jugadorVisual == null)
        {
            jugadorVisual = jugadorObject.transform.GetChild(0);
        }

        if (jugadorVisual == null)
        {
            Debug.LogWarning($"No hay jugador visual asignao en {name}");
            return;
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = jugadorVisual.GetComponent<SpriteRenderer>();
        }

        if (spriteRenderer == null)
        {
            Debug.LogError($"{jugadorVisual.name} no tiene asignado un spriterenderer");
        }

        if (framesIdle.Length < 20)
        {
            Debug.LogError($"No están todos los frames del idle asignados en {name}, solo hay {framesIdle.Length} frames");
            return;
        }

        if (framesWalk.Length < 20)
        {
            Debug.LogError($"No están todos los frames de walk asignados en {name}, solo hay {framesWalk.Length} frames");
            return;
        }

        if (framesHit.Length < 35)
        {
            Debug.LogError($"No están todos los frames de hit asignaos en {name}, solo hay {framesHit.Length} frames");
        }

    }
}
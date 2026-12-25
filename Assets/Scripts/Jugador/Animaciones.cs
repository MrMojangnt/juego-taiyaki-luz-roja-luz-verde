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
    private WaitForSeconds waitHit;

    private void Awake()
    {
        InicializarVariables();
    }

    private void Update()
    {
        if (spriteRenderer == null || hiteado == true) return;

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

        if (framesActuales == null || framesActuales.Length < 20)
        {
            return;
        }

        tiempoPorFrame += Time.deltaTime;
        float duracionFrame = 1f / fpsActuales;

        if (fpsActuales <= 0.01f)
        {
            duracionFrame = 1f;
        }

        if (tiempoPorFrame >= duracionFrame)
        {
            tiempoPorFrame = 0f;
            indiceFrame++;

            if (indiceFrame >= framesActuales.Length)
            {
                indiceFrame = 0;
            }

            spriteRenderer.sprite = framesActuales[indiceFrame];
        }
    }

    public void ActivarGolpe()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        if (framesHit == null || framesHit.Length < 35)
        {
            return;
        }

        if (rutinaHit != null)
        {
            StopCoroutine(rutinaHit);
        }

        float tiempoPorFrameActual = 1f/ fpsHit;

        if(fpsHit <= 0.01f)
        {
            tiempoPorFrameActual = 0.1f;
        }

        waitHit = new WaitForSeconds(tiempoPorFrameActual);

        rutinaHit = StartCoroutine(HitAnimation());    
    }

    private IEnumerator HitAnimation()//ahora si es tapudo el nombre
    {
        hiteado = true;

        for (int i = 0; i < framesHit.Length; i++)
        {
            spriteRenderer.sprite = framesHit[i];
            yield return waitHit;
        }

        indiceFrame = 0;
        tiempoPorFrame = 0f;
        hiteado = false;
        rutinaHit = null;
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
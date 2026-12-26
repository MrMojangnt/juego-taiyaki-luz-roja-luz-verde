using UnityEngine;
using System.Collections;

public class Animaciones : MonoBehaviour
{
    [SerializeField] public SpriteRenderer spriteRenderer;
    [SerializeField] public Transform jugadorVisual;
    private GameObject jugadorObject;


    [Header("Los frames")]
    [SerializeField] private Sprite[] framesIdle;
    [SerializeField] private Sprite[] framesWalk;
    [SerializeField] public Sprite[] framesHit;

    [Header("Velocidades")]
    [SerializeField] private float fpsIdle = 4f;
    [SerializeField] private float fpsWalk = 8f;
    [SerializeField] private float fpsHit = 8f;

    private float tiempoPorFrame;
    private int indiceFrame;

    private bool hiteado; //no se me ocurrió mejor nombre

    private Coroutine rutinaHit;
    private WaitForSeconds waitHit;

    public int direccion;
    private int ultimaDireccion;

    private void Awake()
    {
        InicializarVariables();
    }

    private void Update()
    {
        if (spriteRenderer == null || hiteado == true)
        {
            return;
        }

        Sprite[] framesActuales;
        float fpsActuales;

        if (direccion != ultimaDireccion)
        {
            ultimaDireccion = direccion;
            indiceFrame = 0;
            tiempoPorFrame = 0f;
        }

        if (Player.isMoving)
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

        int inicioBloqueAnimado = IndiceBloqueAnimado(4, framesActuales.Length);

        tiempoPorFrame += Time.deltaTime;
        float duracionFrame = 1f / fpsActuales;

        if (tiempoPorFrame >= duracionFrame)
        {
            tiempoPorFrame = 0f;
            indiceFrame++;

            if (indiceFrame >= 4)
            {
                indiceFrame = 0;
            }

            int indiceFinal = inicioBloqueAnimado + indiceFrame;

            if (indiceFinal >= framesActuales.Length)
            {
                indiceFinal = 0;
            }

            spriteRenderer.sprite = framesActuales[indiceFinal];
        }
    }

    public void ActivarGolpe()
    {
        EscenarioJuego.hiteado = true;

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

        float tiempoPorFrameActual = 1f / fpsHit;

        if (fpsHit <= 0.01f)
        {
            tiempoPorFrameActual = 0.1f;
        }

        waitHit = new WaitForSeconds(tiempoPorFrameActual);

        rutinaHit = StartCoroutine(HitAnimation());
    }

    private IEnumerator HitAnimation()//ahora si es tapudo el nombre
    {
        hiteado = true;
        
        EscenarioJuego.hiteado = hiteado;
        EscenarioJuego.puedeRespawnear = false;

        int inicioHit = IndiceBloqueAnimado(7, framesHit.Length);
        int framesPorBloque = 7;

        if ((inicioHit + framesPorBloque) > framesHit.Length)
        {
            framesPorBloque = framesHit.Length - inicioHit;
        }

        for (int i = 0; i < framesPorBloque; i++)
        {
            spriteRenderer.sprite = framesHit[inicioHit + i];
            yield return waitHit;
        }

        indiceFrame = 0;
        tiempoPorFrame = 0f;
        hiteado = false;
        rutinaHit = null;

        EscenarioJuego.hiteado = false;
        EscenarioJuego.puedeRespawnear = true;
    }

    private int IndiceBloqueAnimado(int framesPorDireccion, int totalFrames)
    {
        int dir = direccion;

        if (dir < 0)
        {
            dir = 0;
        }
        else if (dir > 4)
        {
            dir = 4;
        }

        int indice = dir * framesPorDireccion;

        if ((indice + framesPorDireccion) > totalFrames)
        {
            return 0;
        }

        return indice;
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
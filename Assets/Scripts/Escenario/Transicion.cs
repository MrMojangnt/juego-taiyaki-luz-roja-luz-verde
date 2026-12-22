using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI; //supongo que la usaré xd

public class TransicionController : MonoBehaviour
{
    [SerializeField] public Canvas canvasTransicion;
    [SerializeField] public CanvasGroup grupoFade;
    [SerializeField] public Image imagenDeFondo;

    [Header("Configurcion de la transicion")]
    [SerializeField] public float duracionFade = 0.35f;
    [SerializeField] public Color colorFade = Color.black;
    public bool TransicionActivada;

    private Coroutine rutinaActiva;

    private void Awake()
    {
        if (InicializarVariables() == false) return;

        imagenDeFondo.color = colorFade;
        grupoFade.alpha = 0f;
        grupoFade.blocksRaycasts = false;
        grupoFade.interactable = false;
        canvasTransicion.enabled = false;
    }

    private bool InicializarVariables()
    {
        if (canvasTransicion == null)
        {
            canvasTransicion = GetComponent<Canvas>();
        }

        if (canvasTransicion == null)
        {
            Debug.LogError($"Falta el canvastransicion en {name}");
            return false;
        }

        if (grupoFade == null)
        {
            grupoFade = GetComponent<CanvasGroup>();
        }

        if (grupoFade == null)
        {
            Debug.LogError($"Falta el grupofade en {name}");
            return false;
        }

        if (imagenDeFondo == null)
        {
            imagenDeFondo = GetComponentInChildren<Image>();
        }

        if (imagenDeFondo == null)
        {
            Debug.LogError($"Falta la variable Imagendefodo en {name}");
            return false;
        }

        return true;
    }

    public void EjecutarTransicion(Action alOscurecer, Action alTerminar = null)
    {
        if (TransicionActivada == true) return;
        if (canvasTransicion == null || grupoFade == null || imagenDeFondo == null) return;

        if (rutinaActiva != null)
        {
            StopCoroutine(rutinaActiva);
        }

        rutinaActiva = StartCoroutine(RutinaTransicion(alOscurecer, alTerminar));
    }

    private IEnumerator RutinaTransicion(Action alOscurecer, Action alTerminar = null)
    {
        TransicionActivada = true;
        canvasTransicion.enabled = true;
        grupoFade.blocksRaycasts = true;
        imagenDeFondo.color = colorFade;

        float duracion = duracionFade;
        if (duracion <= 0f)
        {
            duracion = 0.01f;
        }

        float tiempo = 0f;
        while (tiempo < duracion)
        {
            tiempo += Time.unscaledDeltaTime;
            float progreso = tiempo / duracion;
            if (progreso > 1f) progreso = 1f;

            grupoFade.alpha = progreso;
            yield return null;
        }

        grupoFade.alpha = 1f;

        if (alOscurecer != null)
        {
            alOscurecer.Invoke();
        }

        yield return null;

        tiempo = 0f;
        while (tiempo < duracion)
        {
            tiempo += Time.unscaledDeltaTime;
            float progreso = tiempo / duracion;

            if (progreso > 1f) progreso = 1f;

            grupoFade.alpha = 1f - progreso;
            yield return null;
        }

        grupoFade.alpha = 0f;
        grupoFade.blocksRaycasts = false;
        grupoFade.interactable = false;
        canvasTransicion.enabled = false;
        TransicionActivada = false;
        rutinaActiva = null;

        if (alTerminar != null)
        {
            alTerminar.Invoke();
        }
    }
}
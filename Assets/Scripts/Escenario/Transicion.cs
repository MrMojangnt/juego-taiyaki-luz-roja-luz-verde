using Unity.VisualScripting;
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

        if(canvasTransicion == null)
        {
            Debug.LogError($"Falta el canvastransicion en {name}");
            return false;
        }

        if (grupoFade == null)
        {
            grupoFade = GetComponent<CanvasGroup>();
        }

        if(grupoFade == null)
        {
            Debug.LogError($"Falta el grupofade en {name}");
            return false;
        }

        if(imagenDeFondo == null)
        {
            imagenDeFondo = GetComponentInChildren<Image>();
        }

        if(imagenDeFondo == null)
        {
            Debug.LogError($"Falta la variable Imagendefodo en {name}");
            return false;
        }

        return true;
    }
}
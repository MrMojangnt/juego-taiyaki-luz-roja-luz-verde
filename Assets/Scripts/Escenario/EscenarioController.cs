using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;


public enum Estados
{
    MenuPrincipal,
    BarraProgreso,
    Jugando,
    Pausa,
    Configuracion
}

public class EscenarioController : MonoBehaviour
{
    public SemaforoController semaforoController;
    public GameObject Escenario;
    public Estados estadoActual;
    public Canvas[] escenariosCanvas;


    [Header("Lo del jugador")]
    [SerializeField] Player jugadorScript;
    //ya se me olvidó porque era necesario XD

    [Header("Menu Principal")]
    [SerializeField] public Canvas canvasMenuPrincipal;
    [SerializeField] public Image panelMenuPrincipal;
    [SerializeField] public TMP_Text TituloMenuPrincipal;
    [SerializeField] public Button botonJugar;
    [SerializeField] public TMP_Text textoBotonJugar;
    [SerializeField] public Button botonConfiguracion;
    [SerializeField] public TMP_Text textoBotonConfiguracion;
    [SerializeField] public Button botonSalir;
    [SerializeField] public TMP_Text textoBotonSalir;

    [Header("Lo de la pausa")]
    [SerializeField] public Canvas canvasPausa;
    [SerializeField] public Image panelPausa;
    [SerializeField] public TMP_Text textoPausa;
    [SerializeField] public Button botonReanudar;
    [SerializeField] public TMP_Text textoBotonReanudar;
    [SerializeField] public Button botonSalirAlMenu;
    [SerializeField] public TMP_Text textoBotonSalirAlMenu;
    [SerializeField] public Button botonConfiguracionPausa;
    [SerializeField] public TMP_Text textoBotonConfiguracionPausa;
    private bool panelPausaAbierto;

    [Header("Configuracion")] //solo es para el volumen, podes o mutear todo o dejarlo todo alto xd
    [SerializeField] public Canvas canvasConfiguracion;
    [SerializeField] public Image panelConfiguracion;
    [SerializeField] public TMP_Text ttituloConfiguracion;
    [SerializeField] public Button botonSalirAMenuPausa;
    [SerializeField] public Button botonVolumenJuego;//no tiene texto, solo icono
    [SerializeField] public Button botonVolumenMusica;//no tiene texto, solo icono
    public bool volumenMusicaActivado;
    public bool volumenJuegoActivado;
    [SerializeField] public AudioSource audioJuego;
    [SerializeField] public AudioSource audioMusica;
    //como soy boludo y no quiero validar mas, esto para hacer que al presionar escape lleve a un estado distinto
    public bool EsLaConfiguracionDelMenuPrincipal;

    private void Start()
    {
        Escenario = gameObject;
        escenariosCanvas = GetComponentsInChildren<Canvas>();

        if (escenariosCanvas.Length < 4)
        {
            Debug.LogError($"Faltan los otros escenariosen {name}");
        }

        if (audioJuego == null)
        {
            Debug.LogError($"{name} no tiene asignado el AudioSource audioJuego");
            return;
        }

        if (audioMusica == null)
        {
            Debug.LogError($"{name} no tiene asignado el AudioSource audioMusica");
            return;
        }

        CambiarVolumenJuego();
        CambiarVolumenMusica();

        estadoActual = Estados.MenuPrincipal;
        CambiarEstado(estadoActual);

    }

    private void Update()
    {
        var teclado = Keyboard.current;

        if (teclado == null)
        {
            Debug.LogError("LOL NO DETECTA ERROR ESCENARIO CONTROLLER");
            return;
        }

        if (teclado.escapeKey.isPressed == false) return;

        if (teclado.escapeKey.isPressed == true && estadoActual == Estados.Jugando)
        {
            CambiarEstado(Estados.Pausa);
        }

        if (teclado.escapeKey.isPressed == true && estadoActual == Estados.Configuracion && EsLaConfiguracionDelMenuPrincipal == true)
        {
            CambiarEstado(Estados.MenuPrincipal);
        }

        if (teclado.escapeKey.isPressed == true && estadoActual == Estados.Configuracion && EsLaConfiguracionDelMenuPrincipal == false)
        {
            CambiarEstado(Estados.MenuPrincipal);
        }

    }

    //para controlar los estados de escena
    public void CambiarEstado(Estados nuevoEstado)
    {
        switch (nuevoEstado)
        {
            case Estados.MenuPrincipal:
                estadoActual = Estados.MenuPrincipal;
                ActivarMenuPrincipal();
                break;
            case Estados.Jugando:
                estadoActual = Estados.Jugando;
                break;
            case Estados.Pausa:
                estadoActual = Estados.Pausa;
                ActivarMenuPausa();
                break;
            case Estados.Configuracion:
                estadoActual = Estados.Configuracion;
                ActivarMenuConfiguracion();
                break;
        }
    }

    public void DesactivarCanvas(Canvas canvaNombre)
    {
        if (escenariosCanvas.Length >= 4)
        {
            canvasMenuPrincipal.enabled = false;
            canvasPausa.enabled = false;
            canvasConfiguracion.enabled = false;
        }

        canvaNombre.enabled = true;

    }

    public Canvas BuscarCanvasPorSiAcasoSonNulos(string tag)
    {
        var escenariosCanvas = GetComponentsInChildren<Canvas>();

        foreach (Canvas i in escenariosCanvas)
        {
            if (i.CompareTag(tag) == true)
            {
                return i;
            }
        }

        return null;
    }

    //lo del menu principal
    public void ActivarMenuPrincipal()
    {

        if (canvasMenuPrincipal == null)
        {
            canvasMenuPrincipal = BuscarCanvasPorSiAcasoSonNulos("Menu Principal");
        }

        if (canvasMenuPrincipal == null)
        {
            Debug.LogError($"{name} no tiene asignado un canvas para el Menú Principal");
            return;
        }

        DesactivarCanvas(canvasMenuPrincipal);

        SetearElementosMenuPrincipal();
    }

    private void SetearElementosMenuPrincipal()
    {
        TituloMenuPrincipal.text = "Luz Roja, Luz Verde";

        SetearBotonesMenuPrincipal();
    }

    private void SetearBotonesMenuPrincipal()
    {
        if (botonJugar == null || botonConfiguracion == null || botonSalir == null)
        {
            Debug.LogError($"{name} no tiene asignados los botones del menú principal");
            return;
        }

        botonJugar.onClick.RemoveAllListeners();
        botonJugar.onClick.AddListener(() =>
        {
            canvasMenuPrincipal.enabled = false;
            CambiarEstado(Estados.Jugando);
        });
        textoBotonJugar.text = "Jugar";

        botonConfiguracion.onClick.RemoveAllListeners();
        botonConfiguracion.onClick.AddListener(() =>
        {
            //aqui no se borra el menu porque la configuracion no ocupara toda la pantalla
            EsLaConfiguracionDelMenuPrincipal = true;
            CambiarEstado(Estados.Configuracion);
        });
        textoBotonConfiguracion.text = "Configuración";

        botonSalir.onClick.RemoveAllListeners();
        botonSalir.onClick.AddListener(() =>
        {
            Application.Quit();

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        });
        textoBotonSalir.text = "Salir";
    }

    //lo de la pausa
    public void ActivarMenuPausa()
    {
        if (VerificarCanvasYImage() == false) return;

        if (panelPausaAbierto == true) return;

        if(canvasConfiguracion != null && canvasConfiguracion.enabled == true)
        {
            canvasConfiguracion.enabled = false;
        }

        canvasPausa.enabled = true;
        SetearBotonesPausa();
    }
    private bool VerificarCanvasYImage()
    {
        bool verificarCanvasPausa;
        bool verificarPanelPausa;

        if (canvasPausa == null)
        {
            canvasPausa = BuscarCanvasPorSiAcasoSonNulos("Menu Pausa");
        }

        if (canvasPausa == null)
        {
            verificarCanvasPausa = TryGetComponent<Canvas>(out Canvas sa);
            Debug.LogError($"No hay Canvas asignado para la pausa en {name}");
            if (verificarCanvasPausa == false) return false;
        }

        if (panelPausa == null)
        {
            verificarPanelPausa = TryGetComponent<Image>(out Image sa);
            Debug.LogError($"No hay Image asignado para la pause en {name}");
            if (verificarPanelPausa == false) return false;
        }

        return true;
    }

    private void SetearBotonesPausa()
    {
        if (botonSalirAlMenu == null || botonReanudar == null || botonConfiguracionPausa == null)
        {
            Debug.LogError($"Falta asignar un botón en {name}");
            return;
        }

        botonReanudar.onClick.RemoveAllListeners();
        botonSalirAlMenu.onClick.RemoveAllListeners();
        botonConfiguracionPausa.onClick.RemoveAllListeners();

        botonReanudar.onClick.AddListener(() =>
        {
            CambiarEstado(Estados.Jugando);
        });
        textoBotonReanudar.text = "Volver al Juego";//alch no se si suena mejor eso o reanudar que dificil tomar decisiones creativas solo

        botonSalirAlMenu.onClick.AddListener(() =>
        {
            panelPausaAbierto = false;
            CambiarEstado(Estados.MenuPrincipal);
        });
        textoBotonSalirAlMenu.text = "Salir";

        botonConfiguracionPausa.onClick.AddListener(() =>
        {
            EsLaConfiguracionDelMenuPrincipal = false;
            CambiarEstado(Estados.Configuracion);
        });
        textoBotonConfiguracion.text = "Configuracion";

    }

    //lo de la configuracion
    public void ActivarMenuConfiguracion()
    {
        if (canvasConfiguracion == null)
        {
            canvasConfiguracion = BuscarCanvasPorSiAcasoSonNulos("Menu Configuracion");
        }

        if (canvasConfiguracion == null)
        {
            Debug.LogError($"{name} no tiene asignado su canvas para la configuracion");
            return;
        }

        canvasConfiguracion.enabled = true;
        SetearBotonesConfiguracion();
    }

    private void SetearBotonesConfiguracion()
    {
        if (botonVolumenJuego == null || botonVolumenMusica == null || botonSalirAMenuPausa == null)
        {
            Debug.LogError($"{name} no tiene asignados los botones de la configuracion (salir o volumen)");
            return;
        }

        botonVolumenJuego.onClick.RemoveAllListeners();
        botonVolumenMusica.onClick.RemoveAllListeners();
        botonSalirAMenuPausa.onClick.RemoveAllListeners();

        botonVolumenJuego.onClick.AddListener(() =>
        {
            //logica del volumen
            CambiarVolumenJuego();
        });

        botonVolumenMusica.onClick.AddListener(() =>
        {
            //lo mismo que en el volumenJuego
            CambiarVolumenMusica();
        });

        botonSalirAMenuPausa.onClick.AddListener(() =>
        {
            CambiarEstado(Estados.Pausa);
        });
    }

    private void CambiarVolumenJuego()
    {
        if (audioJuego == null) return;

        if (volumenJuegoActivado == true)
        {
            volumenJuegoActivado = false;
            audioJuego.mute = true;
        }
        else
        {
            volumenJuegoActivado = true;
            audioJuego.mute = false;
        }

    }

    private void CambiarVolumenMusica()
    {
        if (audioMusica == null) return;

        if (volumenMusicaActivado == true)
        {
            volumenMusicaActivado = false;
            audioMusica.mute = true;
        }
        else
        {
            volumenMusicaActivado = true;
            audioMusica.mute = false;
        }
    }
}
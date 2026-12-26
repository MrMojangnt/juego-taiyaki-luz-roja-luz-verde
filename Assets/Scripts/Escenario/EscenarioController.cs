using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;


public enum Estados
{
    MenuPrincipal,
    Jugando,
    Pausa,
    Configuracion
}

public class EscenarioController : MonoBehaviour
{
    public GameObject Escenario;
    public Estados estadoActual;
    public Canvas[] escenariosCanvas;

    [Header("Transicion")]
    [SerializeField] public TransicionController transicionControllerScript;

    [Header("Juego")]
    [SerializeField] GameObject escenarioJuegoObject;
    [SerializeField] EscenarioJuego escenarioJuego;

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
    [SerializeField] public Button botonSalirAlMenuPrincipalPausa;
    [SerializeField] public TMP_Text textoBotonSalirAlMenuPrincipalPausa;
    [SerializeField] public Button botonVolumenJuegoPausa;
    [SerializeField] public Button botonVolumenMusicaPausa;
    private bool panelPausaAbierto;

    [Header("Configuracion")] //solo es para el volumen, podes o mutear todo o dejarlo todo alto xd
    [SerializeField] public Canvas canvasConfiguracion;
    [SerializeField] public Image panelConfiguracion;
    [SerializeField] public TMP_Text tituloConfiguracion;
    [SerializeField] public Button botonSalirAlMenuPrincipal;
    [SerializeField] public Button botonVolumenJuego;//no tiene texto, solo icono
    [SerializeField] public Button botonVolumenMusica;//no tiene texto, solo icono
    public bool volumenMusicaActivado;
    public bool volumenJuegoActivado;

    [Header("Audio")]
    [SerializeField] public AudioSFX audioJuegoScript;
    [SerializeField] public AudioSource audioMusica;

    private void Start()
    {
        Escenario = gameObject;
        escenariosCanvas = GetComponentsInChildren<Canvas>();

        if (escenariosCanvas.Length < 3)
        {
            Debug.LogError($"Faltan los otros escenariosen {name}");
        }

        if (audioJuegoScript == null)
        {
            Debug.LogError($"{name} no tiene asignado el AudioSource audioJuego");
            return;
        }

        if (audioMusica == null)
        {
            Debug.LogError($"{name} no tiene asignado el AudioSource audioMusica");
            return;
        }

        if (escenarioJuegoObject == null)
        {
            escenarioJuegoObject = GameObject.FindGameObjectWithTag("in game"); //alch no se me ocurrio mejor nombre
        }

        if (escenarioJuegoObject == null)
        {
            Debug.LogError($"No existe el objeto del escenario o no tiene la tag \"in game\"");
            return;
        }

        if (escenarioJuego == null)
        {
            Debug.LogError($"{name} no tiene asignado escenarioJuego (el script)");
            return;
        }

        escenarioJuegoObject.SetActive(false);
        escenarioJuego.jugadorObject.SetActive(false);

        if (escenarioJuego.jugadorScript != null)
        {
            escenarioJuego.jugadorScript.velocidad = 0f;
        }

        CambiarVolumenJuego();
        CambiarVolumenMusica();

        estadoActual = Estados.MenuPrincipal;
        DesactivarCanvas(canvasMenuPrincipal);
        CambiarEstado(estadoActual);

    }

    private void Update()
    {
        var teclado = Keyboard.current;

        if (teclado == null)
        {
            Debug.LogError("LOL NO DETECTA TECLADO ERROR ESCENARIO CONTROLLER");
            return;
        }


        if (teclado.escapeKey.wasPressedThisFrame == false) return;

        if (teclado.escapeKey.wasPressedThisFrame == true && estadoActual == Estados.Jugando)
        {
            CambiarEstado(Estados.Pausa);
        }
        else if (teclado.escapeKey.wasPressedThisFrame == true && estadoActual == Estados.Configuracion)
        {
            CambiarEstado(Estados.MenuPrincipal);
        }
        else if (teclado.escapeKey.wasPressedThisFrame == true && estadoActual == Estados.Pausa)
        {
            CambiarEstado(Estados.Jugando);
        }

    }

    //para controlar los estados de escena
    public void CambiarEstado(Estados nuevoEstado)
    {
        switch (nuevoEstado)
        {
            case Estados.MenuPrincipal:
                estadoActual = Estados.MenuPrincipal;
                Time.timeScale = 1f;
                escenarioJuego.semaforoControllerScript.jugando = false;
                escenarioJuego.objetoPadre.SetActive(false);
                escenarioJuego.jugadorObject.SetActive(false);
                ActivarMenuPrincipal();
                break;
            case Estados.Jugando:
                estadoActual = Estados.Jugando;
                escenarioJuego.semaforoControllerScript.jugando = true;
                escenarioJuego.objetoPadre.SetActive(true);
                Time.timeScale = 1f;
                ActivarMenuJuego();//lol ni es un menu pero bueno
                break;
            case Estados.Pausa:
                estadoActual = Estados.Pausa;
                Time.timeScale = 0f;
                ActivarMenuPausa();
                break;
            case Estados.Configuracion:
                estadoActual = Estados.Configuracion;
                Time.timeScale = 1f;
                escenarioJuego.semaforoControllerScript.jugando = false;
                escenarioJuego.objetoPadre.SetActive(false);
                escenarioJuego.jugadorObject.SetActive(false);
                ActivarMenuConfiguracion();
                break;
        }
    }

    public void DesactivarCanvas(Canvas canvaNombre)
    {
        if (escenariosCanvas.Length >= 3)
        {
            canvasMenuPrincipal.enabled = false;
            canvasPausa.enabled = false;
            canvasConfiguracion.enabled = false;
        }

        canvaNombre.enabled = true;

    }

    //transicion
    public void CambiarEstadoConFade(TransicionController transicionControllerScript, Estados nuevoEstado, Canvas canvasActual = null)
    {
        MyUtilities.IrAlMenuConFade(transicionControllerScript, this, nuevoEstado, canvasActual);
    }

    //activar menuJuego
    public void ActivarMenuJuego()
    {
        //por si acaso
        estadoActual = Estados.Jugando;
        panelPausaAbierto = false;

        if(Player.isAlive == false)
        {
            escenarioJuego.Respawnear();
        }

        MyUtilities.DesactivarCanvas(gameObject);

        escenarioJuegoObject.SetActive(true);
        escenarioJuego.semaforoObject.SetActive(true);
        escenarioJuego.canvasHUD.enabled = true;
        escenarioJuego.canvasBackground.enabled = true;
        escenarioJuego.vehiculoSpawnerAbajo.enabled = true;
        escenarioJuego.vehiculoSpawnerArriba.enabled = true;
        escenarioJuego.jugadorObject.SetActive(true);
        escenarioJuego.jugadorScript.velocidad = 2f;
    }

    //lo del menu principal
    public void ActivarMenuPrincipal()
    {

        if (canvasMenuPrincipal == null)
        {
            canvasMenuPrincipal = MyUtilities.BuscarCanvasPorSiAcasoSonNulos("Menu Principal", gameObject);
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
            audioJuegoScript.ReproducirClickBotonSound();
            CambiarEstadoConFade(transicionControllerScript, Estados.Jugando);
        });
        textoBotonJugar.text = "Jugar";

        botonConfiguracion.onClick.RemoveAllListeners();
        botonConfiguracion.onClick.AddListener(() =>
        {
            //aqui no se borra el menu porque la configuracion no ocupara toda la pantalla
            audioJuegoScript.ReproducirClickBotonSound();
            CambiarEstado(Estados.Configuracion);
        });
        textoBotonConfiguracion.text = "Configuración";

        botonSalir.onClick.RemoveAllListeners();
        botonSalir.onClick.AddListener(() =>
        {
            audioJuegoScript.ReproducirClickBotonSound();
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
        if (canvasPausa == null)
        {
            canvasPausa = MyUtilities.BuscarCanvasPorSiAcasoSonNulos("Menu Pausa", gameObject);
        }

        if (canvasPausa == null)
        {
            Debug.LogError($"No hay canvas asignado para la pausa en {name}");
            return;
        }

        if (panelPausaAbierto == true) return;

        if (canvasConfiguracion != null && canvasConfiguracion.enabled == true)
        {
            canvasConfiguracion.enabled = false;
        }

        escenarioJuego.jugadorScript.velocidad = 0f;
        panelPausaAbierto = true;
        canvasPausa.enabled = true;
        estadoActual = Estados.Pausa;
        SetearBotonesPausa();
    }

    private void SetearBotonesPausa()
    {
        if (botonSalirAlMenuPrincipalPausa == null || botonReanudar == null || botonVolumenJuegoPausa == null || botonVolumenMusicaPausa == null)
        {
            Debug.LogError($"Falta asignar un botón en {name}");
            return;
        }

        botonReanudar.onClick.RemoveAllListeners();
        botonSalirAlMenuPrincipalPausa.onClick.RemoveAllListeners();
        botonVolumenJuegoPausa.onClick.RemoveAllListeners();
        botonVolumenMusicaPausa.onClick.RemoveAllListeners();

        botonReanudar.onClick.AddListener(() =>
        {
            audioJuegoScript.ReproducirClickBotonSound();
            panelPausaAbierto = false;
            CambiarEstado(Estados.Jugando);
        });
        textoBotonReanudar.text = "Volver al Juego";//alch no se si suena mejor eso o reanudar que dificil tomar decisiones creativas solo

        botonSalirAlMenuPrincipalPausa.onClick.AddListener(() =>
        {
            audioJuegoScript.ReproducirClickBotonSound();
            panelPausaAbierto = false;
            escenarioJuego.EliminarCarros();
            escenarioJuego.semaforoControllerScript.jugando = false;
            escenarioJuego.semaforoObject.SetActive(false);
            CambiarEstadoConFade(transicionControllerScript, Estados.MenuPrincipal);
        });
        textoBotonSalirAlMenuPrincipalPausa.text = "Salir";

        botonVolumenJuegoPausa.onClick.AddListener(() =>
        {
            audioJuegoScript.ReproducirClickBotonSound();
            CambiarVolumenJuego();
        });

        botonVolumenMusicaPausa.onClick.AddListener(() =>
        {
            audioJuegoScript.ReproducirClickBotonSound();
            CambiarVolumenMusica();
        });
    }

    //lo de la configuracion
    public void ActivarMenuConfiguracion()
    {
        if (canvasConfiguracion == null)
        {
            canvasConfiguracion = MyUtilities.BuscarCanvasPorSiAcasoSonNulos("Menu Configuracion", gameObject);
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
        if (botonVolumenJuego == null || botonVolumenMusica == null || botonSalirAlMenuPrincipal == null)
        {
            Debug.LogError($"{name} no tiene asignados los botones de la configuracion (salir o volumen)");
            return;
        }

        botonVolumenJuego.onClick.RemoveAllListeners();
        botonVolumenMusica.onClick.RemoveAllListeners();
        botonSalirAlMenuPrincipal.onClick.RemoveAllListeners();

        botonVolumenJuego.onClick.AddListener(() =>
        {
            //logica del volumen
            audioJuegoScript.ReproducirClickBotonSound();
            CambiarVolumenJuego();
        });

        botonVolumenMusica.onClick.AddListener(() =>
        {
            //lo mismo que en el volumenJuego
            audioJuegoScript.ReproducirClickBotonSound();
            CambiarVolumenMusica();
        });

        botonSalirAlMenuPrincipal.onClick.AddListener(() =>
        {
            audioJuegoScript.ReproducirClickBotonSound();
            CambiarEstado(Estados.MenuPrincipal);
        });
    }

    private void CambiarVolumenJuego()
    {
        if (audioJuegoScript == null) return;

        if (volumenJuegoActivado == true)
        {
            volumenJuegoActivado = false;
            audioJuegoScript.audioJuego.mute = true;
        }
        else
        {
            volumenJuegoActivado = true;
            audioJuegoScript.audioJuego.mute = false;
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
